using System.Reflection;
using System.Reflection.Emit;
using Cat.Messaging.Abstractions;

namespace Cat.Messaging.Tests;

/// <summary>
/// Message types that the sender or the topology must refuse, built in a dynamic assembly.
/// They cannot live in this test assembly, because the emulator tests create the topology of the whole assembly.
/// </summary>
public static class BadMessageTypes
{
    private static readonly ModuleBuilder Module = AssemblyBuilder
        .DefineDynamicAssembly(new AssemblyName("Cat.Messaging.Tests.BadMessageTypes"), AssemblyBuilderAccess.Run)
        .DefineDynamicModule("BadMessageTypes");

    /// <summary>
    /// A class that is both an event and a command message.
    /// </summary>
    public static Type EventAndCommand { get; } = DefineClass("Bad.EventAndCommand", typeof(CatEventMessage), typeof(ICatCommandMessage));

    /// <summary>
    /// A struct that is an event.
    /// </summary>
    public static Type ValueTypeEvent { get; } = DefineStruct("Bad.ValueTypeEvent");

    /// <summary>
    /// An event whose full name has 261 characters.
    /// </summary>
    public static Type TooLong { get; } = DefineClass("Bad." + new string('L', 257), typeof(CatEventMessage));

    /// <summary>
    /// An event whose full name has 260 characters, the longest that Azure Service Bus takes.
    /// </summary>
    public static Type LongestAllowed { get; } = DefineClass("Bad." + new string('A', 256), typeof(CatEventMessage));

    /// <summary>
    /// The assembly that holds the types, for a test of <c>EnsureTopologyAsync</c>.
    /// </summary>
    public static Assembly Assembly => Module.Assembly;

    private static Type DefineClass(string name, Type parent, params Type[] interfaces)
    {
        var type = Module.DefineType(name, TypeAttributes.Public | TypeAttributes.Class, parent, interfaces);
        type.DefineDefaultConstructor(MethodAttributes.Public);
        return type.CreateType();
    }

    private static Type DefineStruct(string name)
    {
        var type = Module.DefineType(name, TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout,
            typeof(ValueType), [typeof(ICatEventMessage)]);

        // Each property of ICatMessage returns its default value.
        foreach (var property in typeof(ICatMessage).GetProperties())
        {
            var getter = type.DefineMethod("get_" + property.Name,
                MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Final | MethodAttributes.HideBySig |
                MethodAttributes.NewSlot | MethodAttributes.SpecialName,
                property.PropertyType, Type.EmptyTypes);
            var il = getter.GetILGenerator();
            var value = il.DeclareLocal(property.PropertyType);
            il.Emit(OpCodes.Ldloca_S, value);
            il.Emit(OpCodes.Initobj, property.PropertyType);
            il.Emit(OpCodes.Ldloc, value);
            il.Emit(OpCodes.Ret);
            type.DefineMethodOverride(getter, property.GetMethod!);
        }

        return type.CreateType();
    }
}

using System;
using System.IO;
using System.Reflection;

namespace Cat.Sagas;

/// <summary>
/// Writes and reads the type names that an instance stores. A name has no assembly version, so a new build or a rollback still reads it.
/// </summary>
internal static class CatSagaTypeNames
{
    /// <summary>
    /// The full name of the type and the name of its assembly, such as <c>Orders.Messages.PaymentTaken, Orders.Core</c>.
    /// </summary>
    public static string Of(Type type)
    {
        return $"{type.FullName ?? type.Name}, {type.Assembly.GetName().Name}";
    }

    /// <summary>
    /// Finds a type by a stored name. It reads the short form and the old assembly qualified form, and ignores the version in it.
    /// </summary>
    public static Type? Find(string name, bool throwOnError)
    {
        return Type.GetType(name, LoadByName, null, throwOnError);
    }

    private static Assembly? LoadByName(AssemblyName name)
    {
        try
        {
            return Assembly.Load(new AssemblyName(name.Name));
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (FileLoadException)
        {
            return null;
        }
    }
}

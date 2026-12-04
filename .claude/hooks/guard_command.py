"""PreToolUse hook for the Bash and PowerShell tools.

Denies the commands that CLAUDE.md forbids:
- sed and awk, because files change only through the Edit or Write tool.
- docker rm -f and docker kill, because they hang Docker Desktop.
- Killing dotnet, dcp or Docker processes, for the same reason.
- git commit with a Co-Authored-By line, because commits carry no attribution.

Claude gets the reason and picks another way.
"""

import json
import re
import sys

# A command starts at the beginning, or after a pipe, a separator, a bracket or a backtick.
START = r"(?:^|[|;&(`{\n])\s*"

RULES = [
    (
        re.compile(START + r"(?:\S*[/\\])?(?:sed|g?awk)(?:\.exe)?(?=\s|$)", re.IGNORECASE),
        "sed and awk are denied. Change a file with the Edit or Write tool, search with Grep, "
        "and use a Python script in the scratchpad for bulk text work.",
    ),
    (
        re.compile(
            r"\bdocker(?:\.exe)?\s+(?:container\s+)?rm\b[^|;&\n]*\s(?:-[a-z]*f[a-z]*|--force)\b",
            re.IGNORECASE,
        ),
        "docker rm -f is denied. It hangs Docker Desktop. Stop the AppHost with the "
        "cat-internal-run-apphost skill instead.",
    ),
    (
        re.compile(r"\bdocker(?:\.exe)?\s+(?:container\s+)?kill\b", re.IGNORECASE),
        "docker kill is denied. It hangs Docker Desktop. Stop the AppHost with the "
        "cat-internal-run-apphost skill instead.",
    ),
]

KILL = re.compile(
    r"\b(?:Stop-Process|spps|taskkill|pkill|killall)\b|" + START + r"kill(?=\s)",
    re.IGNORECASE,
)
TARGET = re.compile(r"\b(?:dotnet|dcp\w*|docker\w*|com\.docker\.\w+)\b", re.IGNORECASE)
KILL_REASON = (
    "Killing dotnet, dcp or Docker processes is denied. It hangs Docker Desktop. "
    "Stop the AppHost with the cat-internal-run-apphost skill instead."
)

COMMIT = re.compile(
    START + r"git(?:\.exe)?\s+(?:-[Cc]\s+\S+\s+)*commit(?:-tree)?(?=\s|$)",
    re.IGNORECASE,
)
ATTRIBUTION = re.compile(r"co-authored-by\s*:", re.IGNORECASE)
ATTRIBUTION_REASON = (
    "A commit message with a Co-Authored-By line is denied. Commits carry no attribution. "
    "Remove the line and commit again."
)


# Quoted text, such as a commit message or a search term, is not a command.
# The order matters: here-strings and heredocs before plain quotes.
QUOTED = [
    re.compile(r"@'.*?'@", re.DOTALL),
    re.compile(r'@".*?"@', re.DOTALL),
    re.compile(r"<<-?\s*(['\"]?)(\w+)\1[^\n]*\n.*?\n\s*\2(?=\s|$)", re.DOTALL),
    re.compile(r"'[^']*'"),
    re.compile(r'"(?:\\.|[^"\\])*"'),
]


def mask_quoted(command):
    for pattern in QUOTED:
        command = pattern.sub("''", command)
    return command


def find_reason(command):
    masked = mask_quoted(command)
    for pattern, reason in RULES:
        if pattern.search(masked):
            return reason
    # The target may be quoted, such as Stop-Process -Name "dotnet". The kill verb may not.
    if KILL.search(masked) and TARGET.search(command):
        return KILL_REASON
    # The line sits in the quoted message, so it is searched in the whole command.
    if COMMIT.search(masked) and ATTRIBUTION.search(command):
        return ATTRIBUTION_REASON
    return None


def main():
    data = json.loads(sys.stdin.buffer.read().decode("utf-8"))
    command = (data.get("tool_input") or {}).get("command") or ""
    reason = find_reason(command)
    if reason:
        output = {
            "hookSpecificOutput": {
                "hookEventName": "PreToolUse",
                "permissionDecision": "deny",
                "permissionDecisionReason": reason,
            }
        }
        sys.stdout.write(json.dumps(output))
    return 0


if __name__ == "__main__":
    sys.exit(main())

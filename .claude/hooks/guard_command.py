"""PreToolUse hook for the Bash and PowerShell tools.

Denies the commands that CLAUDE.md forbids:
- sed and awk, because files change only through the Edit or Write tool.
- docker rm -f and docker kill, because they hang Docker Desktop.
- Killing dotnet, dcp or Docker processes, for the same reason.
- git commit with a Co-Authored-By line, because commits carry no attribution.

Claude gets the reason and picks another way.

Asks the owner before a git tag command that is not clearly read only, such as one
that creates or deletes a tag. A list of the tags runs without a question.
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


# A git tag command with its arguments, up to the next separator.
TAG = re.compile(
    r"(?<![\w-])git(?:\.exe)?\s+(?:(?:-[Cc]\s+\S+|--?[\w-]+(?:=\S+)?)\s+)*tag(?![\w-])([^|;&)}\n]*)",
    re.IGNORECASE,
)
REDIRECT = re.compile(r"[\d*]?>&\d|[\d*]?>>?\s*[^\s|;&)}]+")
CONTINUATION = re.compile(r"[`\\]\r?\n")
# Options that put git tag in a mode that only reads.
TAG_READ_MODE = re.compile(
    r"-l|-v|-l?n\d*|--list|--verify|--(?:no-)?(?:contains|merged)(?:=.*)?|--points-at(?:=.*)?"
)
# Options that only change how the list looks.
TAG_READ_EXTRA = re.compile(
    r"-i|--ignore-case|--sort=.*|--format=.*|--column(?:=.*)?|--no-column|--color(?:=.*)?"
)
TAG_REASON = (
    "This git tag command is not a plain list of the tags. It may create or delete a tag. "
    "Approve it only when the owner asked for it."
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


def is_tag_read(arguments):
    """Tells whether the arguments of git tag clearly only read. Anything unknown does not."""
    tokens = arguments.split()
    options = [token for token in tokens if token.startswith("-")]
    if not all(TAG_READ_MODE.fullmatch(o) or TAG_READ_EXTRA.fullmatch(o) for o in options):
        return False
    # Without a read mode, a name after git tag creates that tag.
    return len(options) == len(tokens) or any(TAG_READ_MODE.fullmatch(o) for o in options)


def find_denial(command, masked):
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


def decide(command):
    """Returns the decision and its reason, or None to leave the command to the settings."""
    masked = mask_quoted(command)
    reason = find_denial(command, masked)
    if reason:
        return "deny", reason
    # Redirects go first, because the & of 2>&1 would otherwise end the arguments.
    joined = REDIRECT.sub(" ", CONTINUATION.sub(" ", masked))
    if any(not is_tag_read(match.group(1)) for match in TAG.finditer(joined)):
        return "ask", TAG_REASON
    return None


def main():
    data = json.loads(sys.stdin.buffer.read().decode("utf-8"))
    command = (data.get("tool_input") or {}).get("command") or ""
    decision = decide(command)
    if decision:
        permission, reason = decision
        output = {
            "hookSpecificOutput": {
                "hookEventName": "PreToolUse",
                "permissionDecision": permission,
                "permissionDecisionReason": reason,
            }
        }
        sys.stdout.write(json.dumps(output))
    return 0


if __name__ == "__main__":
    sys.exit(main())

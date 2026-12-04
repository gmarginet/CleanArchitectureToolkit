"""Reads or writes the Excalidraw scene that is embedded in a *.excalidraw.svg file.

Decode: python excalidraw-payload.py decode <svg> <out.json>
Encode: python excalidraw-payload.py encode <svg> <scene.json>

Decode writes the scene JSON to the JSON file.
Encode replaces the payload between <!-- payload-start --> and <!-- payload-end --> with the scene in the JSON file.
The visible picture in the SVG is not touched. Generate that part separately.
"""

import argparse
import base64
import json
import re
import sys
import zlib
from pathlib import Path

PAYLOAD = re.compile(r"(<!-- payload-start -->)(.*?)(<!-- payload-end -->)", re.DOTALL)


def read_text(path):
    # utf-8-sig drops a byte order mark. newline="" keeps the line endings as they are.
    with open(path, encoding="utf-8-sig", newline="") as file:
        return file.read()


def write_text(path, text):
    with open(path, "w", encoding="utf-8", newline="") as file:
        file.write(text)


def find_payload(svg, svg_path):
    match = PAYLOAD.search(svg)
    if not match:
        sys.exit(f"No payload found in {svg_path}")
    return match


def decode(svg_path, json_path):
    match = find_payload(read_text(svg_path), svg_path)
    outer = json.loads(base64.b64decode(match.group(2).strip()).decode("latin-1"))
    # Every character of "encoded" stands for one byte of a zlib stream.
    scene = zlib.decompress(outer["encoded"].encode("latin-1"))
    Path(json_path).write_bytes(scene)
    print(f"Decoded the scene to {json_path}")


def encode(svg_path, json_path):
    compressed = zlib.compress(read_text(json_path).encode("utf-8"))
    outer = {
        "version": "1",
        "encoding": "bstring",
        "compressed": True,
        "encoded": compressed.decode("latin-1"),
    }
    # json.dumps escapes every character outside ASCII, so the result is safe as Latin-1.
    outer_json = json.dumps(outer, separators=(",", ":"))
    payload = base64.b64encode(outer_json.encode("latin-1")).decode("ascii")

    svg = read_text(svg_path)
    find_payload(svg, svg_path)
    write_text(svg_path, PAYLOAD.sub(lambda m: m.group(1) + payload + m.group(3), svg))
    print(f"Wrote the scene from {json_path} into {svg_path}")


def main():
    parser = argparse.ArgumentParser(description="Reads or writes the scene in a *.excalidraw.svg file.")
    parser.add_argument("mode", choices=["decode", "encode"])
    parser.add_argument("svg", help="the drawing")
    parser.add_argument("json", help="the scene file, written by decode and read by encode")
    args = parser.parse_args()
    action = decode if args.mode == "decode" else encode
    action(args.svg, args.json)


if __name__ == "__main__":
    main()

# Generates extern "C" exports whose names match [LibraryImport("imgui")] entry points.
# The desktop native library aliases those names onto MSVC-mangled C++ symbols.
# Browser wasm has no such aliases, so the first P/Invoke throws DllNotFoundException.

import html
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "Brutal.ImGui"
OUT = Path(__file__).resolve().parent / "imgui_exports.cpp"

CS_TYPE = {
    "void": "void",
    "Bool8": "uint8_t",
    "byte": "uint8_t",
    "sbyte": "int8_t",
    "short": "int16_t",
    "ushort": "uint16_t",
    "int": "int",
    "uint": "unsigned int",
    "long": "int64_t",
    "ulong": "uint64_t",
    "float": "float",
    "double": "double",
    "nint": "intptr_t",
    "nuint": "size_t",
    "void*": "void*",
    "byte*": "uint8_t*",
    "sbyte*": "int8_t*",
    "float2": "ImVec2",
    "float2*": "ImVec2*",
    "float3": "ImVec3",
    "float3*": "ImVec3*",
    "float4": "ImVec4",
    "float4*": "ImVec4*",
    "floatRect": "ImRect",
    "floatRect*": "ImRect*",
    "Bool8*": "bool*",
}


def abi_type(cpp_type: str) -> str:
    if "(*" in cpp_type:
        return " ".join(cpp_type.split())
    cpp = " ".join(cpp_type.split())
    bare = cpp.replace("const ", "").strip()
    if bare.endswith("&"):
        return cpp[:-1].strip() + "*"
    if bare == "bool":
        return "uint8_t"
    if bare == "va_list":
        return "void*"
    # browser-wasm nint is 32 bits. Keep ImU64 inside Dear ImGui and narrow only here.
    if bare == "ImTextureID":
        return "intptr_t"
    return cpp


def safe_name(name: str) -> str:
    name = name.lstrip("@")
    if name in {"in", "out", "ref", "base", "new", "namespace", "class", "template"}:
        return name + "_"
    return name


def declarator(cpp_type: str, name: str) -> str:
    name = safe_name(name)
    if "(*" in cpp_type:
        return re.sub(r"\(\s*\*\s*[A-Za-z_][A-Za-z0-9_]*\s*\)", f"(*{name})", cpp_type, count=1)
    array = re.match(r"^(.*)(\[[^\]]*\])$", cpp_type.strip())
    if array:
        return f"{abi_type(array.group(1))} {name}{array.group(2)}"
    return f"{abi_type(cpp_type)} {name}"


def strip_defaults(params: str) -> str:
    out = []
    depth = 0
    i = 0
    while i < len(params):
        c = params[i]
        if c in "([{":
            depth += 1
            out.append(c)
        elif c in ")]}":
            depth -= 1
            out.append(c)
        elif c == "=" and depth == 0:
            depth2 = 0
            i += 1
            while i < len(params):
                d = params[i]
                if d in "([{":
                    depth2 += 1
                elif d in ")]}":
                    depth2 -= 1
                elif d == "," and depth2 == 0:
                    break
                i += 1
            continue
        else:
            out.append(c)
        i += 1
    return "".join(out)


def split_args(params: str) -> list[str]:
    parts = []
    depth = 0
    buf = []
    for c in params:
        if c in "([{":
            depth += 1
        elif c in ")]}":
            depth -= 1
        if c == "," and depth == 0:
            parts.append("".join(buf).strip())
            buf = []
        else:
            buf.append(c)
    tail = "".join(buf).strip()
    if tail:
        parts.append(tail)
    return [p for p in parts if p]


def split_function(sig: str) -> tuple[str, str]:
    depth = 0
    for i in range(len(sig) - 1, -1, -1):
        if sig[i] == ")":
            depth += 1
        elif sig[i] == "(":
            depth -= 1
            if depth == 0:
                return sig[:i].strip(), sig[i + 1 : -1]
    raise ValueError(sig)


def parse_cpp(sig: str) -> tuple[str, str, list[tuple[str, str]]]:
    sig = html.unescape(sig)
    sig = re.sub(r"\s+IM_\w+\([^)]*\)", "", sig)
    sig = sig.strip()
    if sig.endswith(" const"):
        sig = sig[: -len(" const")].rstrip()
    head, params = split_function(sig)
    head = re.sub(r"^inline\s+", "", head)
    name_match = re.search(r"([A-Za-z_][A-Za-z0-9_]*)\s*$", head)
    if not name_match:
        raise ValueError(sig)
    name = name_match.group(1)
    ret = head[: name_match.start()].strip()
    args = []
    for raw in split_args(strip_defaults(params)):
        raw = raw.strip()
        if raw == "void" or raw == "...":
            continue
        pointer = re.search(r"\(\s*\*\s*([A-Za-z_][A-Za-z0-9_]*)\s*\)", raw)
        if pointer:
            args.append((raw, pointer.group(1)))
            continue
        array = re.search(r"([A-Za-z_][A-Za-z0-9_]*)\s*(\[[^\]]*\])\s*$", raw)
        if array:
            args.append((raw[: array.start(1)].strip() + array.group(2), array.group(1)))
            continue
        match = re.search(r"([A-Za-z_][A-Za-z0-9_]*)\s*$", raw)
        if not match:
            raise ValueError(raw)
        arg_name = match.group(1)
        cpp_type = raw[: match.start()].strip()
        args.append((cpp_type, arg_name))
    return ret, name, args


def cs_to_c(cs_type: str) -> str:
    cs_type = cs_type.strip().removesuffix("?")
    if cs_type in CS_TYPE:
        return CS_TYPE[cs_type]
    return cs_type


def is_member(cs_name: str, cpp_name: str) -> bool:
    suffix = r"(_internal)?(_\d+)?"
    names = [cpp_name]
    stripped = cpp_name.lstrip("_")
    if stripped and stripped != cpp_name:
        names.append(stripped)
    for name in names:
        if re.fullmatch(rf"{re.escape(name)}{suffix}", cs_name):
            return False
        if re.fullmatch(rf".+_{re.escape(name)}{suffix}", cs_name):
            return True
    raise ValueError(f"cannot classify {cs_name} vs {cpp_name}")


def convert_arg(cs_type: str, cpp_type: str, name: str) -> str:
    name = safe_name(name)
    cpp = " ".join(cpp_type.replace("&amp;", "&").split())
    if "(*" in cpp:
        return name
    bare = cpp.replace("const ", "").strip()
    if bare.endswith("&"):
        return f"*{name}"
    if bare == "bool":
        return f"({name} != 0)"
    if bare == "va_list":
        return f"(va_list){name}"
    if bare == "ImTextureID":
        return f"(ImTextureID)(uintptr_t){name}"
    if bare.endswith("*") and cs_type.strip() in ("byte*", "sbyte*", "nint", "void*"):
        return f"({cpp}){name}"
    if "Callback" in bare or bare.endswith("_Fn") or "func" in bare.lower() or bare.endswith("Fn"):
        return f"({cpp}){name}"
    if cs_type.strip() == "nint" and not bare.endswith("*") and bare not in ("int", "unsigned int", "ImGuiID"):
        return f"({cpp}){name}"
    return name


def convert_return(cpp_ret: str, expr: str) -> str:
    cpp = " ".join(cpp_ret.split())
    bare = cpp.replace("const ", "").strip()
    if bare in ("void", ""):
        return f"{expr};"
    if bare.endswith("&"):
        return f"return &({expr});"
    if bare == "bool":
        return f"return ({expr}) ? 1 : 0;"
    if bare == "ImTextureID":
        return f"return (intptr_t)({expr});"
    return f"return {expr};"


def wrapper_return(cpp_ret: str) -> str:
    if " ".join(cpp_ret.split()) in ("void", ""):
        return "void"
    return abi_type(cpp_ret)


def parse_methods() -> list[dict]:
    methods = []
    for path in SRC.rglob("*.cs"):
        text = path.read_text(encoding="utf-8")
        for match in re.finditer(r'\[LibraryImport\("imgui"\)\]', text):
            before = text[: match.start()]
            sigs = re.findall(r"<c>(.*?)</c>", before, flags=re.S)
            if not sigs:
                raise SystemExit(f"no C++ signature before import in {path}")
            cpp_sig = " ".join(sigs[-1].split())
            is_static = cpp_sig.startswith("static ")
            if is_static:
                cpp_sig = cpp_sig[len("static ") :]
            after = text[match.end() :]
            decl = re.search(
                r"public\s+static\s+unsafe\s+partial\s+(.+?)\s+([A-Za-z0-9_]+)\s*\((.*?)\)\s*;",
                after,
                flags=re.S,
            )
            if not decl:
                raise SystemExit(f"no method after import in {path}")
            cs_ret = " ".join(decl.group(1).split())
            cs_name = decl.group(2).lstrip("@")
            raw_params = decl.group(3)
            cs_args = []
            for part in split_args(" ".join(raw_params.split())):
                part = part.strip()
                if not part:
                    continue
                bits = part.split()
                cs_args.append((" ".join(bits[:-1]), bits[-1].lstrip("@")))
            cpp_ret, cpp_name, cpp_args = parse_cpp(cpp_sig)
            methods.append(
                {
                    "cs_name": cs_name,
                    "cs_ret": cs_ret,
                    "cs_args": cs_args,
                    "cpp_ret": cpp_ret,
                    "cpp_name": cpp_name,
                    "cpp_args": cpp_args,
                    "member": is_member(cs_name, cpp_name),
                "static": is_static,
                }
            )
    return methods


def emit(methods: list[dict]) -> str:
    lines = [
        "// Generated by generate_wasm_exports.py. Do not edit.",
        "// extern \"C\" names match [LibraryImport(\"imgui\")] so the browser P/Invoke table can bind them.",
        "#include <stdint.h>",
        "#include \"imgui.h\"",
        "#include \"imgui_internal.h\"",
        "",
        "static_assert(sizeof(ImVec2) == 8, \"ImVec2 must match Brutal.Numerics.float2\");",
        "static_assert(sizeof(ImVec4) == 16, \"ImVec4 must match Brutal.Numerics.float4\");",
        "",
        'extern "C" {',
        "",
    ]
    for method in methods:
        cs_args = method["cs_args"]
        cpp_args = method["cpp_args"]
        member = method["member"]
        if member:
            if not cs_args:
                raise SystemExit(f"member {method['cs_name']} has no target")
            call_cs = cs_args[1:]
        else:
            call_cs = cs_args
        if len(call_cs) != len(cpp_args):
            raise SystemExit(
                f"arity mismatch {method['cs_name']}: csharp {len(call_cs)} cpp {len(cpp_args)} {method['cpp_args']}"
            )
        params = []
        if member:
            target_type, target_name = cs_args[0]
            params.append(f"{cs_to_c(target_type)} {safe_name(target_name)}")
            for (cpp_type, _), (_, cs_name) in zip(cpp_args, call_cs):
                params.append(declarator(cpp_type, cs_name))
        else:
            for (cpp_type, _), (_, cs_name) in zip(cpp_args, cs_args):
                params.append(declarator(cpp_type, cs_name))
        call_args = [
            convert_arg(cs_type, cpp_type, cs_name)
            for (cs_type, cs_name), (cpp_type, _) in zip(call_cs, cpp_args)
        ]
        call = ", ".join(call_args)
        if member and method["static"]:
            owner = re.fullmatch(
                rf"(.+)_{re.escape(method['cpp_name'].lstrip('_'))}(_internal)?(_\d+)?",
                method["cs_name"],
            )
            if not owner:
                raise SystemExit(f"no owner type for {method['cs_name']}")
            expr = f"{owner.group(1)}::{method['cpp_name']}({call})"
        elif member:
            expr = f"{safe_name(cs_args[0][1])}->{method['cpp_name']}({call})"
        else:
            expr = f"ImGui::{method['cpp_name']}({call})"
        ret = wrapper_return(method["cpp_ret"])
        lines.append(f"{ret} {method['cs_name']}({', '.join(params)})")
        lines.append("{")
        if member and method["static"]:
            lines.append(f"    (void){safe_name(cs_args[0][1])};")
        lines.append(f"    {convert_return(method['cpp_ret'], expr)}")
        lines.append("}")
        lines.append("")
    lines.append("}")
    lines.append("")
    return "\n".join(lines)


def main() -> None:
    methods = parse_methods()
    text = emit(methods)
    OUT.write_text(text, encoding="utf-8", newline="\n")
    print(f"wrote {len(methods)} exports to {OUT}")


if __name__ == "__main__":
    main()

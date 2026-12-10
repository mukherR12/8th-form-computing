from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE
from pptx.enum.dml import MSO_THEME_COLOR

# ============================================================
# DaleScript — A-Level Computer Science Presentation
# ============================================================

prs = Presentation()
prs.slide_width = Inches(13.333)
prs.slide_height = Inches(7.5)

# Theme
BG = RGBColor(18, 22, 32)
PANEL = RGBColor(29, 36, 50)
ACCENT = RGBColor(91, 156, 245)
CYAN = RGBColor(80, 210, 210)
WHITE = RGBColor(240, 243, 250)
MUTED = RGBColor(165, 177, 195)
GREEN = RGBColor(120, 210, 150)
ORANGE = RGBColor(245, 174, 92)

FONT = "Aptos"
MONO = "Cascadia Code"


def set_background(slide):
    fill = slide.background.fill
    fill.solid()
    fill.fore_color.rgb = BG


def add_text(slide, text, x, y, w, h, size=20, color=WHITE,
             bold=False, font=FONT, align=None):
    box = slide.shapes.add_textbox(
        Inches(x), Inches(y), Inches(w), Inches(h)
    )
    tf = box.text_frame
    tf.word_wrap = True
    tf.margin_left = Inches(0.05)
    tf.margin_right = Inches(0.05)
    tf.margin_top = Inches(0.03)
    tf.margin_bottom = Inches(0.03)

    p = tf.paragraphs[0]
    p.text = text
    p.font.name = font
    p.font.size = Pt(size)
    p.font.bold = bold
    p.font.color.rgb = color

    if align is not None:
        p.alignment = align

    return box


def add_title(slide, title, subtitle=None):
    add_text(slide, title, 0.65, 0.35, 12, 0.65,
             30, WHITE, True)
    if subtitle:
        add_text(slide, subtitle, 0.68, 1.02, 11.8, 0.4,
                 13, MUTED)


def add_footer(slide, number):
    add_text(slide, "DALESCRIPT  /  COMPILERS & INTERMEDIATE LANGUAGES",
             0.65, 7.12, 10, 0.2, 9, MUTED)
    add_text(slide, f"{number:02}", 12.2, 7.08, 0.45, 0.25,
             10, ACCENT, True, align=PP_ALIGN.RIGHT)


def add_bullet_list(slide, items, x, y, w, h, size=19,
                    color=WHITE, spacing=12):
    box = slide.shapes.add_textbox(
        Inches(x), Inches(y), Inches(w), Inches(h)
    )
    tf = box.text_frame
    tf.word_wrap = True
    tf.margin_left = Inches(0.08)
    tf.margin_right = Inches(0.08)

    for i, item in enumerate(items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.text = item
        p.font.name = FONT
        p.font.size = Pt(size)
        p.font.color.rgb = color
        p.space_after = Pt(spacing)
        p.level = 0

    return box


def add_code(slide, code, x, y, w, h, size=15):
    shape = slide.shapes.add_shape(
        MSO_SHAPE.ROUNDED_RECTANGLE,
        Inches(x), Inches(y), Inches(w), Inches(h)
    )
    shape.fill.solid()
    shape.fill.fore_color.rgb = PANEL
    shape.line.color.rgb = PANEL

    box = slide.shapes.add_textbox(
        Inches(x + 0.18), Inches(y + 0.12),
        Inches(w - 0.36), Inches(h - 0.24)
    )
    tf = box.text_frame
    tf.word_wrap = True
    tf.margin_left = 0
    tf.margin_right = 0
    tf.margin_top = 0

    p = tf.paragraphs[0]
    p.text = code
    p.font.name = MONO
    p.font.size = Pt(size)
    p.font.color.rgb = CYAN

    return box


def add_panel(slide, heading, body, x, y, w, h,
              heading_color=ACCENT):
    shape = slide.shapes.add_shape(
        MSO_SHAPE.ROUNDED_RECTANGLE,
        Inches(x), Inches(y), Inches(w), Inches(h)
    )
    shape.fill.solid()
    shape.fill.fore_color.rgb = PANEL
    shape.line.color.rgb = PANEL

    add_text(slide, heading, x + 0.2, y + 0.16,
             w - 0.4, 0.35, 17, heading_color, True)
    add_text(slide, body, x + 0.2, y + 0.62,
             w - 0.4, h - 0.75, 14, WHITE)


def new_slide(title=None, subtitle=None):
    slide = prs.slides.add_slide(prs.slide_layouts[6])
    set_background(slide)
    if title:
        add_title(slide, title, subtitle)
    return slide


# ------------------------------------------------------------
# 1. Cover
# ------------------------------------------------------------

slide = new_slide()

add_text(slide, "DALESCRIPT", 0.8, 1.65, 11.5, 1.0,
         48, WHITE, True)
add_text(slide, "Building a programming language that compiles to CIL",
         0.85, 2.65, 11.5, 0.65, 23, ACCENT)

add_text(slide,
         "An investigation into compilers, intermediate languages "
         "and the .NET execution environment",
         0.9, 3.55, 10.5, 0.8, 18, MUTED)

add_text(slide, "A-LEVEL COMPUTER SCIENCE  |  10 MINUTES",
         0.9, 6.25, 10, 0.35, 12, CYAN, True)


# ------------------------------------------------------------
# 2. What is a compiler?
# ------------------------------------------------------------

slide = new_slide(
    "What does a compiler actually do?",
    "A compiler translates a program from one representation into another."
)

add_panel(slide, "SOURCE CODE",
          "The human-readable program written in a programming language.",
          0.7, 2.0, 3.7, 1.7)

add_panel(slide, "COMPILER",
          "Analyses the program, checks its structure and meaning, "
          "then generates another representation.",
          4.8, 2.0, 3.7, 1.7, CYAN)

add_panel(slide, "OUTPUT",
          "The translated program: machine code, bytecode or another "
          "intermediate representation.",
          8.9, 2.0, 3.7, 1.7, GREEN)

add_text(slide, "Source code  →  Translation  →  Executable representation",
         1.1, 4.35, 11.2, 0.55, 21, WHITE, True,
         align=PP_ALIGN.CENTER)

add_bullet_list(slide, [
    "Detects syntax errors and, depending on the compiler, type errors.",
    "Transforms high-level constructs into lower-level operations.",
    "Allows programmers to work at a higher level of abstraction."
], 1.25, 5.15, 10.8, 1.3, 16)

add_footer(slide, 2)


# ------------------------------------------------------------
# 3. Compiler stages
# ------------------------------------------------------------

slide = new_slide(
    "How does a compiler work?",
    "A typical compiler separates translation into multiple stages."
)

stages = [
    ("1. Lexing", "Characters → tokens"),
    ("2. Parsing", "Tokens → syntax tree"),
    ("3. Semantic analysis", "Types, names and scope"),
    ("4. Code generation", "Syntax tree → target code")
]

for i, (heading, body) in enumerate(stages):
    x = 0.65 + i * 3.15
    add_panel(slide, heading, body, x, 2.0, 2.85, 1.65,
              [ACCENT, CYAN, ORANGE, GREEN][i])

    if i < 3:
        add_text(slide, "→", x + 2.85, 2.55, 0.3, 0.4,
                 22, MUTED, True)

add_code(slide,
         'int score: 42;\nMailDale(score);',
         0.9, 4.35, 4.5, 1.35, 17)

add_bullet_list(slide, [
    "The lexer recognises tokens such as identifiers, numbers and operators.",
    "The parser checks whether those tokens follow the language grammar.",
    "Semantic analysis checks whether the program makes sense.",
    "The backend generates the target representation."
], 5.8, 4.2, 6.5, 2.0, 15)

add_footer(slide, 3)


# ------------------------------------------------------------
# 4. Intermediate languages
# ------------------------------------------------------------

slide = new_slide(
    "What is an intermediate language?",
    "An intermediate representation sits between source code and the final machine code."
)

add_code(slide,
         "DaleScript source\n       ↓\nCompiler\n       ↓\nCIL (Common Intermediate Language)\n       ↓\n.NET runtime\n       ↓\nNative machine instructions",
         0.9, 2.0, 5.3, 3.8, 17)

add_bullet_list(slide, [
    "CIL is the intermediate language used by the .NET ecosystem.",
    "It is lower-level than C# or DaleScript, but not tied to one CPU architecture.",
    "It describes operations, method calls, types and control flow.",
    "Different .NET languages can target the same CIL representation."
], 6.7, 2.1, 5.6, 3.5, 17)

add_text(slide,
         "C#  ─┐\nF#   ─┼──→ CIL ──→ .NET runtime\nDale ─┘",
         7.0, 5.65, 5.0, 0.9, 17, CYAN, True, MONO)

add_footer(slide, 4)


# ------------------------------------------------------------
# 5. How CIL is executed
# ------------------------------------------------------------

slide = new_slide(
    "How does CIL become executable?",
    "The Common Language Runtime (CLR) manages execution."
)

add_panel(slide, "1. ASSEMBLY",
          "The compiler produces a .NET assembly containing CIL and metadata.",
          0.7, 2.0, 3.7, 1.8)

add_panel(slide, "2. CLR",
          "The runtime loads the assembly, resolves types and methods, "
          "and provides managed execution services.",
          4.8, 2.0, 3.7, 1.8, CYAN)

add_panel(slide, "3. JIT COMPILER",
          "Methods are compiled into native CPU instructions, commonly "
          "when they are first needed.",
          8.9, 2.0, 3.7, 1.8, GREEN)

add_bullet_list(slide, [
    "JIT means Just-In-Time compilation.",
    "The runtime can provide garbage collection, exception handling "
    "and type safety services.",
    ".NET also supports ahead-of-time compilation in suitable deployment modes."
], 1.1, 4.55, 11.0, 1.8, 17)

add_footer(slide, 5)


# ------------------------------------------------------------
# 6. Comparison
# ------------------------------------------------------------

slide = new_slide(
    "Why use an intermediate language?",
    "Different compilation approaches make different trade-offs."
)

# Table
rows = [
    ["Approach", "Advantages", "Trade-offs"],
    ["Native compilation",
     "Direct machine code; can run without a language VM.",
     "Often architecture-specific; portability requires recompilation."],
    ["Interpretation",
     "Flexible; can execute source or bytecode directly.",
     "Repeated interpretation can introduce runtime overhead."],
    ["CIL + CLR",
     "Portable managed representation; .NET libraries and runtime services.",
     "Requires a compatible .NET runtime; JIT can add startup overhead."]
]

table_shape = slide.shapes.add_table(
    4, 3, Inches(0.65), Inches(2.0),
    Inches(12.0), Inches(3.8)
)
table = table_shape.table

table.columns[0].width = Inches(2.0)
table.columns[1].width = Inches(5.0)
table.columns[2].width = Inches(5.0)

for r, row in enumerate(rows):
    for c, value in enumerate(row):
        cell = table.cell(r, c)
        cell.text = value
        cell.fill.solid()
        cell.fill.fore_color.rgb = PANEL if r else ACCENT

        for paragraph in cell.text_frame.paragraphs:
            paragraph.font.name = FONT
            paragraph.font.size = Pt(13 if r else 15)
            paragraph.font.bold = (r == 0)
            paragraph.font.color.rgb = WHITE

add_text(slide,
         "There is no universally best approach: the right choice depends "
         "on portability, performance, deployment and runtime requirements.",
         0.9, 6.1, 11.5, 0.55, 15, CYAN)

add_footer(slide, 6)


# ------------------------------------------------------------
# 7. DaleScript syntax
# ------------------------------------------------------------

slide = new_slide(
    "Introducing DaleScript",
    "A custom statically typed language with a deliberately different syntax."
)

add_code(slide,
         'int score: 32;\n'
         'string name: "Dale";\n'
         '\n'
         'score: score + 1;\n'
         '\n'
         'if (score > 32) {\n'
         '    MailDale(name);\n'
         '}',
         0.85, 2.0, 6.0, 3.9, 17)

add_bullet_list(slide, [
    "Types are explicit: int, string and other declared types.",
    "A colon is used for assignment/declaration.",
    "Braces group blocks of statements.",
    "MailDale is the language's output function.",
    "The syntax is a design decision, independent of the target IL."
], 7.35, 2.1, 5.2, 3.7, 16)

add_text(slide,
         "The compiler translates the meaning of the syntax, "
         "not its visual resemblance to another language.",
         1.0, 6.15, 11.2, 0.45, 16, CYAN, True,
         align=PP_ALIGN.CENTER)

add_footer(slide, 7)


# ------------------------------------------------------------
# 8. DaleScript compiler architecture
# ------------------------------------------------------------

slide = new_slide(
    "How DaleScript is compiled",
    "The compiler is implemented in C# and targets the .NET ecosystem."
)

add_code(slide,
         "DaleScript source\n"
         "      ↓\n"
         "Lexer and parser\n"
         "      ↓\n"
         "Abstract syntax tree (AST)\n"
         "      ↓\n"
         "Semantic analysis\n"
         "      ↓\n"
         "CIL code generation\n"
         "      ↓\n"
         ".NET assembly",
         0.8, 1.85, 5.2, 4.5, 16)

add_bullet_list(slide, [
    "C# is the implementation language of the compiler.",
    "The compiler analyses DaleScript syntax and builds an AST.",
    "Semantic analysis checks types, declarations and references.",
    "A code-generation backend emits CIL and assembly metadata.",
    "Mono.Cecil is a possible library for creating and modifying .NET assemblies."
], 6.5, 2.0, 5.8, 3.8, 16)

add_text(slide,
         "Important: the implementation language (C#) is not the language "
         "being compiled (DaleScript).",
         0.95, 6.3, 11.5, 0.4, 15, CYAN, True,
         align=PP_ALIGN.CENTER)

add_footer(slide, 8)


# ------------------------------------------------------------
# 9. Example CIL
# ------------------------------------------------------------

slide = new_slide(
    "From DaleScript to CIL",
    "A simple expression demonstrates how high-level syntax becomes stack operations."
)

add_code(slide,
         "DaleScript:\n"
         "int result: 4 + 5;",
         0.8, 2.0, 5.3, 1.3, 17)

add_code(slide,
         "Illustrative CIL:\n"
         "ldc.i4.4\n"
         "ldc.i4.5\n"
         "add\n"
         "stloc.0",
         6.8, 2.0, 5.3, 2.5, 17)

add_bullet_list(slide, [
    "ldc.i4.4 pushes the integer 4 onto the evaluation stack.",
    "ldc.i4.5 pushes the integer 5.",
    "add pops the two values and pushes their sum.",
    "stloc.0 stores the result in a local variable."
], 1.0, 4.5, 11.0, 1.7, 16)

add_text(slide,
         "CIL is stack-based: many instructions consume values from "
         "and place results onto an evaluation stack.",
         1.0, 6.35, 11.0, 0.4, 15, CYAN, True,
         align=PP_ALIGN.CENTER)

add_footer(slide, 9)


# ------------------------------------------------------------
# 10. .NET interoperability
# ------------------------------------------------------------

slide = new_slide(
    "Using the .NET ecosystem",
    "Compiling to CIL makes existing .NET libraries accessible."
)

add_code(slide,
         "DaleScript\n"
         "    ↓\n"
         "CIL method call\n"
         "    ↓\n"
         ".NET assembly reference\n"
         "    ↓\n"
         "Library method",
         0.8, 2.0, 4.8, 3.3, 17)

add_bullet_list(slide, [
    "The compiler can generate calls to methods in referenced .NET assemblies.",
    "For example, DaleScript could use generic collections such as List<T>.",
    "The compiler must resolve types and methods and emit compatible signatures.",
    "This avoids having to reimplement every data structure and utility."
], 6.0, 2.0, 6.1, 3.0, 16)

add_panel(slide, "DALESCRIPT RUNTIME",
          "A runtime library can provide language-specific behaviour, "
          "such as MailDale and recursive collection formatting.",
          2.0, 5.4, 9.3, 1.1, GREEN)

add_footer(slide, 10)


# ------------------------------------------------------------
# 11. Demonstration and evaluation
# ------------------------------------------------------------

slide = new_slide(
    "Demonstration and evaluation",
    "A compiler is best understood by following a program through the pipeline."
)

add_code(slide,
         'int score: 32;\n'
         'score: score + 1;\n'
         'MailDale(score);',
         0.8, 2.0, 4.8, 2.5, 17)

add_bullet_list(slide, [
    "Show the source program.",
    "Explain how tokens and syntax are recognised.",
    "Show the generated CIL or assembly output, if available.",
    "Run the resulting .NET program.",
    "Discuss what happens when the source contains a syntax or type error."
], 6.0, 2.0, 6.0, 3.2, 16)

add_text(slide,
         "Evaluation: targeting CIL gives DaleScript access to the .NET "
         "runtime and ecosystem, but introduces a dependency on that environment.",
         0.95, 5.8, 11.4, 0.8, 17, CYAN, True,
         align=PP_ALIGN.CENTER)

add_footer(slide, 11)


# ------------------------------------------------------------
# 12. Conclusion and bibliography
# ------------------------------------------------------------

slide = new_slide(
    "Conclusion and further reading",
    "The key idea: a language's syntax and its execution target are separate."
)

add_bullet_list(slide, [
    "A compiler translates source code into another representation.",
    "CIL allows multiple languages to share the .NET execution environment.",
    "The CLR can JIT-compile CIL into native machine instructions.",
    "DaleScript uses this ecosystem rather than targeting one processor directly."
], 0.9, 1.8, 11.4, 2.0, 17)

add_text(slide, "SOURCES", 0.9, 4.15, 2.0, 0.3,
         14, ACCENT, True)

sources = [
    "Microsoft Learn — Managed execution process",
    "https://learn.microsoft.com/dotnet/standard/managed-execution-process",
    "ECMA-335 — Common Language Infrastructure",
    "https://ecma-international.org/publications-and-standards/standards/ecma-335/",
    "Mono.Cecil — .NET assembly manipulation library",
    "https://github.com/jbevain/cecil"
]

add_bullet_list(slide, sources, 0.95, 4.55, 11.4, 1.8, 11, MUTED, 5)

add_text(slide,
         "AI acknowledgement: ChatGPT (OpenAI) assisted with research, "
         "planning and drafting. Verify implementation claims against the source code.",
         0.95, 6.55, 11.4, 0.35, 10, MUTED)

add_footer(slide, 12)


# ============================================================
# Save
# ============================================================

prs.save("DaleScript_Compiler_Presentation.pptx")
print("Presentation created successfully.")
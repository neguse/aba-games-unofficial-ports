"""A lub that draws, plays and loads nothing, for running a game's C without a window.

Every function of the engine that the C of `tcs c` can call returns an empty value: false, 0, "", an empty list, null.
A file stays pending (IoStatus.Pending is 0), as before the first frame that has it.
App.Args gives the words of the command line.
The vertices drawn are counted, and a test reads the count through tests/NullLub.ref.cs.
"""
from pathlib import Path
import re
import subprocess
import sys
sys.path.insert(0, str(Path(__file__).resolve().parent.parent / 'tools'))
from lub_tools import to_c

SOURCE = r'''
#include "tcs_c.h"
#include <stdio.h>
#include <string.h>

static int32_t drawn_vertices;
static int word_count;
static char **words;

static void empty(TcsHeap *heap, const TcsType *type, char *into) {
  switch (type->kind) {
  case TCS_STRING:
    *(TcsString **)into = tcs_string(heap, "", 0);
    break;
  case TCS_LIST:
    *(TcsList **)into = tcs_list(heap, type, 0);
    break;
  case TCS_CLASS:
    *(void **)into = tcs_object(heap, type);
    for (int32_t i = 0; i < type->member_count; i++)
      empty(heap, type->members[i].type, *(char **)into + type->members[i].offset);
    break;
  case TCS_VALUE:
    for (int32_t i = 0; i < type->member_count; i++)
      empty(heap, type->members[i].type, into + type->members[i].offset);
    break;
  default:
    memset(into, 0, type->size);
  }
}

#define EMPTY(name)                                                                        \
  void name(TcsHeap *heap, void *into, void *const *arguments, const TcsSignature *types) { \
    (void)arguments;                                                                        \
    if (types->result)                                                                      \
      empty(heap, types->result, into);                                                     \
  }
@functions@

void Lub_App_Args(TcsHeap *heap, void *into, void *const *arguments, const TcsSignature *types) {
  (void)arguments;
  TcsList *all = tcs_list(heap, types->result, word_count - 1);
  for (int i = 1; i < word_count; i++)
    ((TcsString **)all->items)[i - 1] = tcs_string_z(heap, words[i]);
  *(TcsList **)into = all;
}

void Lub_Gfx_Draw(TcsHeap *heap, void *into, void *const *arguments, const TcsSignature *types) {
  (void)heap; (void)into; (void)types;
  drawn_vertices += *(const int32_t *)arguments[1];
}

void NullLub_DrawnVertices(TcsHeap *heap, void *into, void *const *arguments, const TcsSignature *types) {
  (void)heap; (void)arguments; (void)types;
  *(int32_t *)into = drawn_vertices;
}

extern const TcsProgram tcs_program;

int main(int argc, char **argv) {
  word_count = argc;
  words = argv;
  TcsHeap *heap = tcs_heap_new(&tcs_program, NULL);
  if (!heap)
    return 1;
  bool ended = tcs_start(heap) && tcs_main(heap);
  if (!ended)
    fprintf(stderr, "%s\n", tcs_stopped(heap)->text);
  tcs_heap_free(heap);
  return ended ? 0 : 1;
}
'''


def build(lub, sources, output, cc, native=()):
    """Make the C# `sources`, which start with a static Main, into a program that runs without a window, and return its path.

    `native` is what the C compiler needs for the C functions that the sources declare.
    """
    lub, output = Path(lub).resolve(), Path(output)
    to_c(lub, sources, output)
    glue = (lub / 'src/gen/lub_glue.c').read_text(encoding='utf-8')
    names = re.findall(r'^  \{"(Lub_\w+)", \w+\},$', glue, re.M)
    own = ['Lub_App_Args', 'Lub_Gfx_Draw']
    if not set(own) <= set(names):
        raise ValueError('the table of functions in src/gen/lub_glue.c is not as expected')
    (output / 'null_lub.c').write_text(SOURCE.replace('@functions@', '\n'.join(f'EMPTY({name})' for name in names if name not in own)),
                                       encoding='utf-8')
    runtime = lub / 'src/tcs-runtime'
    program = output.resolve() / 'program'
    subprocess.run([cc, '-std=gnu17', '-O2', '-ffp-contract=off', '-fno-fast-math', '-w', '-I', str(runtime), '-I', str(lub / 'include'),
                    str(output / 'game.c'), str(output / 'null_lub.c'),
                    *[str(path) for folder in ['.', 'fmt', 'math', 'utf8'] for path in sorted((runtime / folder).glob('*.c'))],
                    *map(str, native), '-lm', '-o', str(program)], check=True)
    return program

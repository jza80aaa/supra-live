// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
namespace SupraInstaller {
static class L {

    internal static volatile int Index;
    internal static string T(string ja,string en,string de){return Index==2?de:Index==1?en:ja;}
    internal static UiLine M(string ja,string en,string de){return new UiLine(ja,en,de);}
}
}

// Copyright (c) 2025-2026 Smersh
// SPDX-License-Identifier: AGPL-3.0-only OR LicenseRef-llvm_espb-Commercial
// See LICENSE and COMMERCIAL-LICENSE.md for licensing terms.

using System;
using System.IO;
using System.Text;

namespace ESPB_Runtime
{
    public static class TranslationFacade
    {
        public static string Translate(string[] args)
        {
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                try
                {
                    Program.Run(args, stringWriter);
                }
                catch (Exception ex)
                {
                     stringWriter.WriteLine("Translation failed with an exception:");
                     stringWriter.WriteLine(ex.ToString());
                }
            }

            return stringBuilder.ToString();
        }
    }
}
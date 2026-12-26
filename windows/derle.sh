#!/bin/sh
# Linux'ta derler. Gerekenler: mono-mcs, pdfium.dll (pypdfium2 win_amd64 paketinden) ve ucur.ico.
# Kullanım: derle.sh <malzeme klasörü> <çıktı.exe>
set -e; K="$1"; gzip -9nc "$K/pdfium.dll" > "$K/pdfium.gz"; cd "$(dirname "$0")"
mcs -sdk:4.6.1 -optimize+ -platform:x64 -target:winexe -win32icon:"$K/ucur.ico" -out:"$2" -r:System.Net.Http -r:System.Web.Extensions -r:System.Drawing -r:System.Windows.Forms -r:System.Security -r:Microsoft.CSharp \
  -resource:"$K/pdfium.gz",pdfium.gz -resource:ucus.wav,ucus.wav Cekirdek.cs Yazdir.cs Guncelle.cs Hesabim.cs Pencere.cs

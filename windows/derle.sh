#!/bin/sh
# Linux'ta derler. Gerekenler: mono-mcs, pdfium.dll (pypdfium2 win_amd64 paketinden), Duz.ttf ve Kalin.ttf (Lexend'in sabit kalınlıkları).
# Kullanım: derle.sh <malzeme klasörü> <çıktı.exe>
set -e; K="$1"; gzip -9nc "$K/pdfium.dll" > "$K/pdfium.gz"; cd "$(dirname "$0")"
mcs -sdk:4.8 -optimize+ -platform:x64 -target:winexe -win32icon:"$K/ucur.ico" -out:"$2" -r:System.Net.Http -r:System.Web.Extensions -r:System.Drawing -r:System.Windows.Forms -r:System.Security -r:Microsoft.CSharp \
  -resource:"$K/pdfium.gz",pdfium.gz -resource:"$K/Duz.ttf",Duz.ttf -resource:"$K/Kalin.ttf",Kalin.ttf Cekirdek.cs Yazdir.cs Pencere.cs

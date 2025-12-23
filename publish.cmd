@echo off
echo Publishing 32-bit version...
dotnet publish AvaloniaEazFixer\AvaloniaEazFixer.csproj -c Release -r win-x86 --self-contained true /p:PublishSingleFile=true -o .\Dist\x86

echo Publishing 64-bit version...
dotnet publish AvaloniaEazFixer\AvaloniaEazFixer.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o .\Dist\x64

echo Publishing complete!
pause

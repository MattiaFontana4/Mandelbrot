
:: Imposta l’include path del Windows SDK per trovare d2d1effecthelpers.hlsli
set INCLUDEPATH="C:\Program Files (x86)\Windows Kits\10\Include\10.0.26100.0\um"

:: 1) Compila la funzione export per lo shader linking degli effetti D2D
C:\"Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\fxc" Mandelbrot.hlsl /nologo /T lib_4_0 ^
    /D D2D_FUNCTION /D D2D_ENTRY=main ^
    /Fl Mandelbrot.fxlib /I %INCLUDEPATH%

:: 2) Compila lo shader completo e incorpora l’export via /setprivate
C:\"Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\fxc" Mandelbrot.hlsl /nologo /T ps_4_0 ^
    /D D2D_FULL_SHADER /D D2D_ENTRY=main /E main ^
    /setprivate Mandelbrot.fxlib ^
    /Fo Mandelbrot.bin /I %INCLUDEPATH%

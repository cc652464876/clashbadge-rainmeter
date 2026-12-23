[Variables]
@IncludeClashBadge=#CURRENTPATH#..\ClashBadge.ini

[Metadata]
Name=ClashBadge
Author=local
Information=Clash mode badge. Sizes are integer pixels in each skin file.
Version=1.5

[MeasureClash]
Measure=WebParser
URL=http://#ControllerAddress#/configs
Header=Authorization: Bearer #ControllerSecret#
ProxyServer=/none
Flags=ForceReload
RegExp=(?siU)"mode"\s*:\s*"([^"]*)"
StringIndex=1
UpdateRate=1
ErrorString=Offline
FinishAction=[!UpdateMeasure MeasureText][!UpdateMeter *][!Redraw]

[MeasureText]
Measure=String
String=[MeasureClash]
DynamicVariables=1
RegExpSubstitute=1
Substitute="(?i)^global$":"Global","(?i)^rule$":"Rule","(?i)^direct$":"Direct","^$":"Offline"
IfMatch=Global
IfMatchAction=[!SetOption MeterBg RightGrad "270 | 52,208,88,255 ; 0.0 | 40,167,69,255 ; 1.0"][!UpdateMeter MeterBg][!Redraw]
IfMatch2=Direct
IfMatchAction2=[!SetOption MeterBg RightGrad "270 | 158,158,158,255 ; 0.0 | 122,122,122,255 ; 1.0"][!UpdateMeter MeterBg][!Redraw]
IfMatch3=Rule
IfMatchAction3=[!SetOption MeterBg RightGrad "270 | 0,146,218,255 ; 0.0 | 0,100,160,255 ; 1.0"][!UpdateMeter MeterBg][!Redraw]
IfMatch4=Offline
IfMatchAction4=[!SetOption MeterBg RightGrad "270 | 130,130,130,255 ; 0.0 | 96,96,96,255 ; 1.0"][!UpdateMeter MeterBg][!Redraw]

[MeterModeGauge]
Meter=String
Text=Global
FontFace=#FontFace#
FontSize=#Font#
FontWeight=#FontWeight#
FontColor=0,0,0,0
AntiAlias=1
X=([MeterLabel:X]+[MeterLabel:W]+#Gap#)
Y=#LabelY#
DynamicVariables=1

[MeterBg]
Meter=Shape
DynamicVariables=1
Shape=Rectangle 0,0,([MeterLabel:X]+[MeterLabel:W]+#Gap#+[MeterModeGauge:W]+#Pad#),#H#,#R# | Fill LinearGradient RightGrad | StrokeWidth 0
Shape2=Rectangle 0,0,([MeterLabel:X]+[MeterLabel:W]+#Pad#),#H#,#R# | Fill LinearGradient LeftGrad | StrokeWidth 0
Shape3=Rectangle ([MeterLabel:X]+[MeterLabel:W]+#Seam#),0,#SeamW#,#H# | Fill LinearGradient LeftGrad | StrokeWidth 0
LeftGrad=270 | 68,77,86,255 ; 0.0 | 36,41,46,255 ; 1.0
RightGrad=270 | 52,208,88,255 ; 0.0 | 40,167,69,255 ; 1.0

[MeterIcon]
Meter=Shape
X=#IconX#
Y=(Floor((#H#-#Icon#)/2))
W=#Icon#
H=#Icon#
AntiAlias=1
; Vector paths from ClashVergeCat.svg, cropped to the avatar.
Shape=Path Cat | Extend CatFill | StrokeWidth 0
Shape2=Path LeftEye
Shape3=Path RightEye
Shape4=Path Nose
Shape5=Combine Shape | Exclude Shape2 | Exclude Shape3 | Exclude Shape4 | Scale (#Icon#/168),(#Icon#/168),0,0
Cat=3.1485,101.162 | CurveTo 10.268,80.75,4.9467,94.004,7.3276,87.297 | CurveTo 10.897,75.36,11.0282,79.055,10.9973,77.185 | CurveTo 10.2796,40.187,10.277,63.74,10.0712,52.016 | CurveTo 19.1779,2.5293,10.3799,34.561,11.0822,3.1201 | CurveTo 24.0014,3.442,20.9556,2.399,22.5634,2.7032 | CurveTo 32.46,9.5533,26.5997,4.7756,29.4192,6.8127 | CurveTo 56.288,33.184,40.725,17.001,48.184,25.7564 | CurveTo 61.59,36.378,57.515,34.304,60.143,36.472 | CurveTo 62.736,36.174,61.968,36.353,62.35,36.286 | CurveTo 77.438,33.334,68.408,34.555,73.309,33.609 | CurveTo 99.803,34.638,84.677,32.854,92.534,32.984 | CurveTo 106.406,36.296,102.098,35.16,104.299,35.712 | CurveTo 112.684,32.943,108.385,36.851,111.152,34.325 | CurveTo 119.815,26.0335,115.267,30.6129,117.644,28.3096 | CurveTo 139.514,6.8765,126.201,19.3396,132.399,12.6375 | CurveTo 145.812,3.0468,141.374,5.3731,143.647,3.8738 | CurveTo 151.206,3.1894,147.228,2.509,149.906,2.1871 | CurveTo 154.737,9.1214,152.916,4.5013,154.058,6.9947 | CurveTo 156.578,16.8461,155.571,11.7262,156.184,14.3011 | CurveTo 158.407,41.573,157.694,24.0982,158.304,32.34 | CurveTo 158.249,64.18,158.523,51.956,158.47,59.492 | CurveTo 157.716,77.638,158.02,69.102,157.842,73.588 | CurveTo 158.442,80.913,157.681,78.786,157.979,79.886 | CurveTo 165.457,101.134,161.436,87.606,163.774,94.346 | CurveTo 166.055,107.493,165.966,103.191,166.298,105.363 | CurveTo 160.043,122.768,165.434,113.018,162.945,118.192 | CurveTo 144.272,140.983,156.05,129.069,150.794,135.141 | CurveTo 113.228,160.426,134.821,149.447,124.473,155.928 | CurveTo 67.112,164.137,98.081,166.485,82.709,167.723 | CurveTo 49.253,157.728,61.228,162.785,55.276,160.648 | CurveTo 18.9927,135.797,38.014,152.277,27.9271,144.967 | CurveTo 7.81,121.444,14.5988,131.288,10.8713,126.504 | CurveTo 2.5234,106.589,5.1358,117.019,2.8437,111.808 | CurveTo 3.1485,101.162,2.4257,105.014,2.634,103.205 | ClosePath 1
LeftEye=36.214,107.75 | CurveTo 53.949,119.459,39.668,115.198,46.394,118.856 | CurveTo 60.093,118.632,55.84,119.611,57.888,119.336 | CurveTo 64.854,114.399,62.359,117.913,63.946,116.501 | CurveTo 59.549,100.449,67.004,109.441,63.002,103.297 | CurveTo 41.945,94.317,54.748,96.493,48.038,93.963 | CurveTo 36.218,96.831,39.635,94.453,37.726,95.291 | CurveTo 36.214,107.75,33.386,99.724,34.605,104.283 | ClosePath 1
RightEye=120.29,94.66 | CurveTo 104.029,104.483,113.946,95.939,107.83,99.101 | CurveTo 101.71,112.024,102.508,106.642,101.459,109.388 | CurveTo 109.18,119.15,102.138,116.477,105.225,118.4 | CurveTo 126.993,113.491,115.308,120.315,122.543,117.96 | CurveTo 129.539,95.641,130.678,109.791,135.949,99.744 | CurveTo 120.29,94.66,126.977,94.004,123.273,94.057 | ClosePath 1
Nose=72.838,135.324 | CurveTo 81.991,142.202,75.439,138.474,78.418,141.057 | CurveTo 93.344,136.367,85.835,143.428,90.828,139.232 | CurveTo 95.358,133.328,94.131,135.471,95.007,134.526 | CurveTo 93.687,130.831,95.667,132.273,94.467,131.218 | CurveTo 90.322,129.788,92.604,130.295,91.483,129.948 | CurveTo 77.017,129.763,85.952,129.179,81.517,129.171 | CurveTo 73.602,130.753,75.867,129.915,74.729,130.245 | CurveTo 71.777,133.519,72.688,131.165,71.318,132.309 | CurveTo 72.838,135.324,72.021,134.16,72.375,134.762 | ClosePath 1
CatFill=Fill Color 255,255,255,255
; Color stops from ClashVergeCircle.svg.
CatGradient=270 | 247,125,179,255 ; 0.0 | 144,130,255,255 ; 1.0

[MeterLabelShadow]
Meter=String
Text=Clash
FontFace=#FontFace#
FontSize=#Font#
FontWeight=#FontWeight#
FontColor=1,1,1,77
X=#LabelX#
Y=#ShadowY#
AntiAlias=1
DynamicVariables=1

[MeterLabel]
Meter=String
Text=Clash
FontFace=#FontFace#
FontSize=#Font#
FontWeight=#FontWeight#
FontColor=255,255,255,255
X=#LabelX#
Y=#LabelY#
AntiAlias=1
DynamicVariables=1

[MeterModeShadow]
Meter=String
MeasureName=MeasureText
Text=%1
FontFace=#FontFace#
FontSize=#Font#
FontWeight=#FontWeight#
FontColor=1,1,1,77
StringAlign=Center
X=([MeterLabel:X]+[MeterLabel:W]+#Gap#+([MeterModeGauge:W]/2))
Y=#ShadowY#
AntiAlias=1
DynamicVariables=1

[MeterMode]
Meter=String
MeasureName=MeasureText
Text=%1
FontFace=#FontFace#
FontSize=#Font#
FontWeight=#FontWeight#
FontColor=255,255,255,255
StringAlign=Center
X=([MeterLabel:X]+[MeterLabel:W]+#Gap#+([MeterModeGauge:W]/2))
Y=#LabelY#
AntiAlias=1
DynamicVariables=1

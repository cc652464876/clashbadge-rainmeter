[Variables]
TwoModeTip=全局 ↔ 直连。点击头像可切换循环方式。
ThreeModeTip=规则 → 全局 → 直连。点击头像可切换循环方式。

[MeasureToggle]
Measure=Plugin
Plugin=RunCommand
Program=#CURRENTPATH#@Resources\ClashBadgeControl.exe
Parameter=#CycleChoice#
State=Hide
DynamicVariables=1
OutputType=UTF8
Timeout=5000
FinishAction=[!CommandMeasure MeasureClick "HotkeyFinished()"]

[MeasureClick]
Measure=Script
ScriptFile=#CURRENTPATH#@Resources\Click.lua

[MeterProfileClick]
Meter=Image
SolidColor=0,0,0,1
X=0
Y=0
W=#LabelX#
H=#H#
MouseActionCursor=1
ToolTipText=#TwoModeTip#
LeftMouseUpAction=[!CommandMeasure MeasureClick "ToggleProfile()"]

[MeterModeClick]
Meter=Image
SolidColor=0,0,0,1
X=([MeterLabel:X]+[MeterLabel:W]+#Pad#)
Y=0
W=(#Gap#+[MeterModeGauge:W])
H=#H#
DynamicVariables=1
MouseActionCursor=1
ToolTipText=点击切换 Clash 代理模式。
LeftMouseUpAction=[!CommandMeasure MeasureClick "ToggleMode()"]

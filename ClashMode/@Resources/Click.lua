local threeModes, switching = false, false

local function showProfile()
    local fill = threeModes and 'Fill LinearGradient CatGradient' or 'Fill Color 255,255,255,255'
    SKIN:Bang('!SetOption', 'MeterIcon', 'CatFill', fill)
    SKIN:Bang('!UpdateMeter', 'MeterIcon')
    SKIN:Bang('!SetOption', 'MeterProfileClick', 'ToolTipText',
        SKIN:GetVariable(threeModes and 'ThreeModeTip' or 'TwoModeTip'))
    SKIN:Bang('!UpdateMeter', 'MeterProfileClick')
    SKIN:Bang('!Redraw')
end

function Initialize()
    threeModes = SKIN:GetVariable('CycleRule', 'no'):match('^%s*(.-)%s*$'):lower() == 'yes'
    showProfile()
end

function ToggleProfile()
    threeModes = not threeModes
    SKIN:Bang('!WriteKeyValue', 'Variables', 'CycleRule', threeModes and 'yes' or 'no',
        SKIN:GetVariable('ROOTCONFIGPATH') .. 'ClashBadge.ini')
    showProfile()
end

function ToggleMode()
    if switching then return end
    switching = true
    SKIN:Bang('!SetVariable', 'CycleChoice', threeModes and 'three' or 'two')
    SKIN:Bang('!UpdateMeasure', 'MeasureToggle')
    SKIN:Bang('!CommandMeasure', 'MeasureToggle', 'Run')
end

function HotkeyFinished()
    switching = false
    local output = SKIN:GetMeasure('MeasureToggle'):GetStringValue()
    if not output:match('^OK|') then
        local message = output:match('^ERROR|([^\r\n]+)') or 'Mode hotkey did not complete.'
        SKIN:Bang('!Log', 'Clash badge: ' .. message, 'Warning')
    end
    SKIN:Bang('!CommandMeasure', 'MeasureClash', 'Update')
    SKIN:Bang('!UpdateMeasure', 'MeasureClash')
end

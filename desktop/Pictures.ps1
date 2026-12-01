# Original editable trial illustrations; not validated AAC symbols.
$script:pictureNames = @('Yes','No','Hello','Okay','Stop','Bye','Like','Dislike','Thanks','Help','Want','Break','Not sure','Something else','Drink','Show me','More','Bathroom','Play?','My turn','Look','Join in','Your turn','Fun','New game','Take turns','Again','Love')
function Get-Child([double]$x=0, [double]$y=0, [double]$scale=1, [string]$pose='open', [string]$mood='happy', [string]$shirt='#F1AD4C') {
    $arms = switch ($pose) {
        'wave' { 'M22,36 L13,29 L10,17 M42,36 L49,47' }
        'reach' { 'M22,35 L13,28 M42,35 L53,23' }
        'hold' { 'M22,36 L24,43 L31,40 M42,36 L40,43 L33,40' }
        'point' { 'M22,36 L14,46 M42,35 L54,30 L60,30' }
        'chest' { 'M22,36 L16,43 M42,36 L35,39 L30,35' }
        'stop' { 'M22,36 L14,46 M42,36 L49,30 L49,19' }
        default { 'M22,36 L12,41 M42,36 L52,41' }
    }
    $mouth = switch ($mood) { 'sad' { 'M27,23 Q32,18 37,23' } 'unsure' { 'M28,23 L36,21' } default { 'M27,21 Q32,27 37,21' } }
    $s = $scale.ToString([Globalization.CultureInfo]::InvariantCulture)
    $tx = $x.ToString([Globalization.CultureInfo]::InvariantCulture)
    $ty = $y.ToString([Globalization.CultureInfo]::InvariantCulture)
    return '<Canvas><Canvas.RenderTransform><TransformGroup><ScaleTransform ScaleX="' + $s + '" ScaleY="' + $s + '"/><TranslateTransform X="' + $tx + '" Y="' + $ty + '"/></TransformGroup></Canvas.RenderTransform><Path Data="M27,47 L25,59 M37,47 L39,59" Stroke="#427D9A" StrokeThickness="7"/><Path Data="' + $arms + '" Stroke="#E9AD79" StrokeThickness="6"/><Path Data="M22,32 Q32,28 42,32 L43,48 L21,48 Z" Fill="' + $shirt + '"/><Ellipse Canvas.Left="20" Canvas.Top="5" Width="24" Height="24" Fill="#E9AD79"/><Path Data="M20,15 Q16,0 32,2 Q48,0 44,15 Q40,12 39,9 Q35,14 32,9 Q28,14 25,9 Z" Fill="#5A3932"/><Path Data="M27,17 L27,18 M37,17 L37,18 ' + $mouth + '" Stroke="#50372F" StrokeThickness="1.8"/></Canvas>'
}
function Get-Ball([int]$x=40, [int]$y=40) {
    return '<Canvas Canvas.Left="' + $x + '" Canvas.Top="' + $y + '"><Ellipse Width="20" Height="20" Fill="#EC785C"/><Path Data="M2,8 Q10,15 18,9 M9,1 Q4,10 9,19" Stroke="#FFF1CE" StrokeThickness="2"/></Canvas>'
}
function Get-Block([int]$x=43, [int]$y=27, [string]$color='#79AE91') {
    return '<Rectangle Canvas.Left="' + $x + '" Canvas.Top="' + $y + '" Width="16" Height="16" RadiusX="2" RadiusY="2" Fill="' + $color + '"/>'
}
function New-Picture([int]$index) {
    $shape = switch ($index) {
        0 { '<Ellipse Canvas.Left="9" Canvas.Top="10" Width="41" Height="43" Fill="#E9AD79"/><Path Data="M10,24 Q7,6 29,6 Q51,6 50,24 Q44,20 41,16 Q35,21 29,16 Q23,21 18,16 Z" Fill="#5A3932"/><Path Data="M21,30 L21,32 M38,30 L38,32 M21,39 Q29,49 39,39" Stroke="#50372F" StrokeThickness="2.5"/><Path Data="M57,23 L57,42 M53,37 L57,42 L61,37" Stroke="#548E71" StrokeThickness="3"/>' }
        1 { (Get-Child -x 0 -y -1 -scale 1 -mood 'unsure') + '<Path Data="M19,34 L44,48 M44,34 L19,48" Stroke="#E9AD79" StrokeThickness="7"/><Path Data="M8,12 L15,12 M49,12 L57,12" Stroke="#C3746A" StrokeThickness="2"/>' }
        2 { (Get-Child -pose 'wave') + '<Path Data="M3,11 Q0,17 3,23 M7,9 L7,7" Stroke="#C38A60" StrokeThickness="2"/>' }
        3 { '<Path Data="M21,29 L30,20 L33,7 Q42,4 42,14 L39,25 L52,25 Q60,25 57,34 L51,52 L22,52 Z" Fill="#E9AD79"/><Rectangle Canvas.Left="7" Canvas.Top="29" Width="13" Height="24" RadiusX="3" RadiusY="3" Fill="#6DABA1"/>' }
        4 { '<Path Data="M17,41 L10,31 Q8,26 12,25 L21,32 L20,15 Q20,10 24,11 L28,28 L28,9 Q29,4 33,8 L35,27 L38,12 Q40,7 43,12 L42,30 L46,21 Q50,16 52,21 L49,44 Q46,57 33,57 Q22,57 17,41 Z" Fill="#E9AD79"/><Path Data="M26,37 Q31,32 36,35" Stroke="#C78252" StrokeThickness="2"/>' }
        5 { '<Path Data="M32,57 L32,7 L58,7 L58,57" Stroke="#8EB7BC" StrokeThickness="5"/><Path Data="M34,10 L47,16 L47,54 L34,57 Z" Fill="#D2E6E5"/>' + (Get-Child -x -7 -y 14 -scale 0.72 -pose 'wave') }
        6 { '<Path Data="M21,29 L30,20 L33,7 Q42,4 42,14 L39,25 L52,25 Q60,25 57,34 L51,52 L22,52 Z" Fill="#E9AD79"/><Rectangle Canvas.Left="7" Canvas.Top="29" Width="13" Height="24" RadiusX="3" RadiusY="3" Fill="#6DABA1"/>' }
        7 { '<Canvas><Canvas.RenderTransform><RotateTransform Angle="180" CenterX="32" CenterY="32"/></Canvas.RenderTransform><Path Data="M21,29 L30,20 L33,7 Q42,4 42,14 L39,25 L52,25 Q60,25 57,34 L51,52 L22,52 Z" Fill="#E9AD79"/><Rectangle Canvas.Left="7" Canvas.Top="29" Width="13" Height="24" RadiusX="3" RadiusY="3" Fill="#A495B9"/></Canvas>' }
        8 { '<Path Data="M32,35 C7,20 19,4 32,16 C45,4 57,20 32,35 Z" Fill="#E87583"/><Path Data="M6,40 L19,51 L44,51 L58,37 M18,39 L27,43 L39,43" Stroke="#E9AD79" StrokeThickness="7"/>' }
        9 { (Get-Child -x -2 -y 25 -scale 0.57 -pose 'reach') + (Get-Child -x 27 -scale 0.97 -shirt '#6DABA1') + '<Path Data="M28,39 L36,40" Stroke="#E9AD79" StrokeThickness="4"/>' }
        10 { '<Ellipse Canvas.Left="30" Canvas.Top="8" Width="10" Height="10" Fill="#B7865F"/><Ellipse Canvas.Left="49" Canvas.Top="8" Width="10" Height="10" Fill="#B7865F"/><Ellipse Canvas.Left="30" Canvas.Top="12" Width="29" Height="24" Fill="#CBA175"/><Ellipse Canvas.Left="32" Canvas.Top="32" Width="25" Height="25" Fill="#CBA175"/><Ellipse Canvas.Left="39" Canvas.Top="37" Width="12" Height="15" Fill="#F4D7B3"/><Path Data="M39,22 L39,23 M50,22 L50,23 M44,27 L46,27" Stroke="#5A3932" StrokeThickness="2"/><Path Data="M2,54 L2,43 L12,32 Q16,28 18,32 L13,41 L22,42 L19,54 Z" Fill="#E9AD79"/>' }
        11 { '<Ellipse Canvas.Left="6" Canvas.Top="31" Width="53" Height="28" Fill="#A6C6D8"/><Path Data="M29,36 Q45,23 53,40 L47,51 L25,49 Z" Fill="#F1AD4C"/><Ellipse Canvas.Left="7" Canvas.Top="23" Width="26" Height="23" Fill="#E9AD79"/><Path Data="M7,32 Q5,18 19,20 Q27,19 31,25 L19,27 Z" Fill="#5A3932"/><Path Data="M13,34 Q16,37 19,34 M23,35 L25,35" Stroke="#50372F" StrokeThickness="1.8"/>' }
        12 { Get-Child -pose 'open' -mood 'unsure' }
        13 { (Get-Child -x -8 -y 5 -scale 0.8 -pose 'point') + (Get-Block) + (Get-Ball -x 4 -y 44) }
        14 { '<Path Data="M16,26 L9,26 Q1,26 4,40 Q5,47 17,45 M48,26 L55,26 Q63,26 60,40 Q59,47 47,45" Stroke="#68A8C5" StrokeThickness="5"/><Path Data="M14,22 L50,22 L46,54 Q32,59 18,54 Z" Fill="#83BED7"/><Path Data="M13,22 Q13,15 21,15 L25,15 L25,7 L36,7 L39,15 L44,15 Q51,15 51,22 Z" Fill="#548DAA"/><Ellipse Canvas.Left="26" Canvas.Top="32" Width="12" Height="12" Fill="#DDF0F4"/>' }
        15 { '<Path Data="M7,14 Q21,10 32,17 Q43,10 57,14 L57,48 Q43,44 32,51 Q21,44 7,48 Z" Fill="#B6D7E0"/><Path Data="M32,17 L32,51" Stroke="#6D9CA9" StrokeThickness="2"/><Ellipse Canvas.Left="13" Canvas.Top="22" Width="12" Height="12" Fill="#EAA653"/><Path Data="M47,58 L36,48 L24,34 Q21,29 25,28 L35,38 L39,33 L52,43 Z" Fill="#E9AD79"/>' }
        16 { '<Ellipse Canvas.Left="9" Canvas.Top="33" Width="47" Height="13" Fill="#C4E2E2"/><Path Data="M9,38 L56,38 Q52,57 32,57 Q13,57 9,38 Z" Fill="#6CA9AD"/><Ellipse Canvas.Left="18" Canvas.Top="30" Width="10" Height="8" Fill="#EAA653"/><Ellipse Canvas.Left="35" Canvas.Top="30" Width="10" Height="8" Fill="#EAA653"/><Path Data="M43,3 L43,12 L34,18 L25,13 L16,16 L13,12 L25,7 L33,9 L34,3 Z" Fill="#E9AD79"/><Ellipse Canvas.Left="22" Canvas.Top="20" Width="10" Height="8" Fill="#EAA653"/>' }
        17 { '<Rectangle Canvas.Left="11" Canvas.Top="7" Width="20" Height="29" RadiusX="4" RadiusY="4" Fill="#B6D7E0"/><Path Data="M14,34 L55,34 Q54,47 40,48 L42,57 L25,57 L26,46 Q16,44 14,34 Z" Fill="#E7F0F0" Stroke="#87AEB8" StrokeThickness="2"/><Ellipse Canvas.Left="16" Canvas.Top="30" Width="39" Height="10" Fill="#FFFFFF" Stroke="#87AEB8" StrokeThickness="2"/><Path Data="M17,15 L23,15" Stroke="#548DAA" StrokeThickness="3"/>' }
        18 { '<Ellipse Canvas.Left="4" Canvas.Top="18" Width="35" Height="35" Fill="#EC785C"/><Path Data="M7,29 Q22,42 37,30 M22,19 Q12,35 22,52" Stroke="#FFF1CE" StrokeThickness="3"/>' + (Get-Block -x 43 -y 39) + (Get-Block -x 43 -y 21 -color '#EAA653') }
        19 { (Get-Child -x 2 -pose 'hold') + (Get-Ball -x 24 -y 36) }
        20 { '<Path Data="M39,24 C8,-3 5,25 30,27 C9,42 27,49 39,30 C51,49 69,42 48,27 C73,25 70,-3 39,24 Z" Fill="#D694B3"/><Path Data="M39,19 L39,35" Stroke="#856487" StrokeThickness="3"/><Path Data="M8,57 L8,46 L17,35 Q20,31 23,35 L19,43 L27,44 L24,57 Z" Fill="#E9AD79"/>' }
        21 { (Get-Child -x -5 -y 19 -scale 0.65 -pose 'reach') + (Get-Child -x 26 -y 19 -scale 0.65 -shirt '#6DABA1') + (Get-Ball -x 24 -y 43) }
        22 { '<Path Data="M3,46 L19,46 L28,51 L44,46 Q49,44 47,41 L31,43 L26,38 L15,37 L3,37 Z" Fill="#E9AD79"/><Rectangle Canvas.Left="1" Canvas.Top="35" Width="9" Height="15" Fill="#6DABA1"/>' + (Get-Ball -x 25 -y 20) + '<Path Data="M47,20 L59,20 M55,16 L59,20 L55,24" Stroke="#75A89A" StrokeThickness="2"/>' }
        23 { '<Ellipse Canvas.Left="8" Canvas.Top="7" Width="48" Height="49" Fill="#E9AD79"/><Path Data="M9,24 Q4,1 32,3 Q59,1 55,24 Q47,19 44,14 Q37,20 32,14 Q26,20 20,14 Z" Fill="#5A3932"/><Path Data="M18,30 Q22,25 26,30 M38,30 Q42,25 46,30" Stroke="#50372F" StrokeThickness="2.5"/><Path Data="M20,37 L44,37 Q42,54 32,54 Q22,54 20,37 Z" Fill="#784B45"/><Path Data="M25,49 Q32,43 39,49" Stroke="#E88D92" StrokeThickness="4"/>' }
        24 { '<Path Data="M5,12 L22,12 C16,0 38,0 32,12 L45,12 L45,27 C59,20 59,43 45,36 L45,52 L31,52 C38,64 16,64 22,52 L5,52 L5,37 C18,43 18,21 5,27 Z" Fill="#79AE91"/><Path Data="M50,11 L61,11 L61,30 L50,30 C60,24 60,17 50,21 Z" Fill="#EAA653"/>' }
        25 { '<Path Data="M25,57 L32,42 L39,57 Z" Fill="#EAA653"/><Path Data="M7,42 L58,34" Stroke="#79AE91" StrokeThickness="5"/>' + (Get-Child -x -4 -y 6 -scale 0.55 -pose 'hold') + (Get-Child -x 30 -y -1 -scale 0.55 -pose 'hold' -shirt '#6DABA1') }
        26 { '<Path Data="M12,57 L12,24 L28,24 L28,57 M13,40 L27,40 M13,49 L27,49" Stroke="#78A6BC" StrokeThickness="3"/><Path Data="M27,24 Q32,48 56,53 L56,59 Q29,57 21,28 Z" Fill="#EAA653"/><Path Data="M42,23 A10,10 0 1 0 40,9 M40,4 L40,10 L46,10" Stroke="#79AE91" StrokeThickness="2.5"/>' }
        27 { '<Path Data="M32,54 C-7,30 11,0 32,19 C53,0 71,30 32,54 Z" Fill="#E87583"/><Path Data="M15,22 Q15,15 23,15" Stroke="#FAD5CE" StrokeThickness="3"/>' }
        28 { (Get-Child -pose 'reach') + '<Path Data="M49,51 L58,51 M54,47 L49,51 L54,55" Stroke="#6DABA1" StrokeThickness="3"/>' }
        29 { (Get-Child -x -6 -y 16 -scale 0.7 -pose 'reach') + (Get-Child -x 27 -y 16 -scale 0.7 -shirt '#6DABA1') + (Get-Ball -x 23 -y 38) }
        30 { (Get-Child -pose 'chest') + '<Rectangle Canvas.Left="24" Canvas.Top="33" Width="16" Height="10" RadiusX="2" RadiusY="2" Fill="#FFFFFF"/><Path Data="M27,37 L37,37 M27,40 L33,40" Stroke="#6DABA1" StrokeThickness="1.5"/>' }
        31 { '<Ellipse Canvas.Left="5" Canvas.Top="38" Width="54" Height="19" Fill="#B6D7E0"/><Path Data="M13,41 L13,25 Q7,20 13,15 Q31,5 49,15 Q55,20 49,25 L49,41 Z" Fill="#D99B58"/><Path Data="M17,38 L17,24 Q12,20 17,18 Q31,11 45,18 Q50,20 45,24 L45,38 Z" Fill="#F5D7A3"/><Path Data="M18,42 L45,42" Stroke="#79AE91" StrokeThickness="4"/><Path Data="M18,46 L45,46" Stroke="#E87565" StrokeThickness="3"/>' }
        default { throw 'Unknown picture index.' }
    }
    $xml = '<Viewbox xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Width="64" Height="64"><Canvas Width="64" Height="64"><Canvas.Resources><Style TargetType="Path"><Setter Property="StrokeStartLineCap" Value="Round"/><Setter Property="StrokeEndLineCap" Value="Round"/><Setter Property="StrokeLineJoin" Value="Round"/></Style></Canvas.Resources>' + $shape + '</Canvas></Viewbox>'
    return [Windows.Markup.XamlReader]::Parse($xml)
}
$script:pictureNames += @('Come here', 'Play with me', 'My name', 'Hungry')
function New-PersonPicture([int]$Index) {
    $colors = @('#F1AD4C','#6DABA1','#A495B9','#78A6BC','#B99474','#8DAE77')
    $shape = Get-Child -shirt $colors[$Index % $colors.Count]
    if ($Index -eq 5) {
        # Beau: shorter toddler silhouette, large head, short limbs and a pacifier.
        $shape = '<Path Data="M27,49 L26,56 M37,49 L38,56" Stroke="#E9AD79" StrokeThickness="7"/>' +
            '<Path Data="M22,38 L16,43 M42,38 L48,43" Stroke="#E9AD79" StrokeThickness="6"/>' +
            '<Path Data="M23,34 Q32,31 41,34 L43,49 Q38,53 32,49 Q26,53 21,49 Z" Fill="#8DAE77"/>' +
            '<Path Data="M27,36 Q32,40 37,36" Stroke="#D9E9CD" StrokeThickness="2"/>' +
            '<Ellipse Canvas.Left="18" Canvas.Top="11" Width="28" Height="27" Fill="#E9AD79"/>' +
            '<Path Data="M26,15 Q25,8 32,10 Q38,8 38,14 Q32,12 31,16" Fill="#79533D"/>' +
            '<Path Data="M26,23 L26,25 M38,23 L38,25" Stroke="#50372F" StrokeThickness="2"/>' +
            '<Ellipse Canvas.Left="24" Canvas.Top="28" Width="16" Height="8" Fill="#7BB9D2"/>' +
            '<Ellipse Canvas.Left="28" Canvas.Top="29" Width="8" Height="6" Fill="#D9EEF5"/>' +
            '<Ellipse Canvas.Left="29" Canvas.Top="32" Width="6" Height="6" Stroke="#3E7896" StrokeThickness="2"/>'
    }
    if ($Index -eq 4) {
        # Grandpa: an open bald crown with short grey hair at the temples.
        $shape = $shape.Replace('<Path Data="M20,15 Q16,0 32,2 Q48,0 44,15 Q40,12 39,9 Q35,14 32,9 Q28,14 25,9 Z" Fill="#5A3932"/>',
            '<Path Data="M21,12 Q18,16 21,23 L24,24 L24,17 L25,13 Z M43,12 Q46,16 43,23 L40,24 L40,17 L39,13 Z" Fill="#A3A7AE"/><Path Data="M21,16 L22,20 M43,16 L42,20" Stroke="#D9DCE1" StrokeThickness="1.2"/>')
    }
    if ($Index -eq 1) {
        # Dad: blue baseball cap with a visible brim and a brown beard.
        $shape = $shape.Replace('M27,21 Q32,27 37,21', '')
        $shape += '<Path Data="M21,20 Q24,23 27,22 Q32,20 37,22 Q40,23 43,20 L43,27 Q40,33 32,34 Q24,33 21,27 Z" Fill="#5A3932"/>' +
            '<Path Data="M27,25 Q32,30 37,25" Stroke="#F5D2B4" StrokeThickness="1.8"/>' +
            '<Path Data="M18,14 Q18,1 32,1 Q46,1 46,14 Z" Fill="#3C719B"/>' +
            '<Path Data="M19,13 L44,13 L55,16 Q57,20 49,20 L36,17 L19,17 Z" Fill="#294F72"/>' +
            '<Path Data="M32,3 Q37,7 37,12" Stroke="#79A1BF" StrokeThickness="1.5"/>'
    }
    if ($Index -eq 0) {
        # Mom: long black hair, warm brown skin and a gold dress.
        $shape = '<Path Data="M16,19 Q15,3 32,3 Q49,3 48,19 L50,44 Q42,49 37,42 L27,42 Q20,49 14,44 Z" Fill="#222126"/>' +
            '<Path Data="M27,49 L26,59 M37,49 L38,59" Stroke="#536E80" StrokeThickness="6"/>' +
            '<Path Data="M23,35 L13,44 M41,35 L51,44" Stroke="#A66D49" StrokeThickness="6"/>' +
            '<Path Data="M24,31 Q32,28 40,31 L46,51 Q32,55 18,51 Z" Fill="#F1AD4C"/>' +
            '<Ellipse Canvas.Left="20" Canvas.Top="9" Width="24" Height="23" Fill="#A66D49"/>' +
            '<Path Data="M18,21 Q16,5 32,5 Q48,5 46,21 L42,18 Q36,15 34,10 Q29,18 18,21 Z" Fill="#222126"/>' +
            '<Path Data="M22,12 Q26,7 31,7 M45,25 L46,39" Stroke="#44424A" StrokeThickness="1.5"/>' +
            '<Path Data="M20,15 Q21,5 32,5 Q43,5 44,15" Stroke="#F5C447" StrokeThickness="3" Fill="Transparent"/>' +
            '<Path Data="M27,22 L27,23 M37,22 L37,23 M27,26 Q32,31 37,26" Stroke="#382820" StrokeThickness="1.8"/>' +
            '<Path Data="M27,32 Q32,38 37,32" Stroke="#FFF0CE" StrokeThickness="2"/>' +
            '<Ellipse Canvas.Left="19" Canvas.Top="25" Width="3" Height="3" Fill="#FFF0CE"/><Ellipse Canvas.Left="42" Canvas.Top="25" Width="3" Height="3" Fill="#FFF0CE"/>'
    }
    if ($Index -in @(2,6,8)) {
        # Grandma keeps her bun; GaGa has short hair and glasses; Nenaw has a curly perm.
        $dress = switch ($Index) { 2 { '#A495B9' } 6 { '#6DABA1' } 8 { '#D58E9D' } }
        $backHair = '<Ellipse Canvas.Left="24" Canvas.Top="1" Width="16" Height="13" Fill="#A3A7AE"/><Path Data="M18,19 Q16,5 32,5 Q48,5 46,19 L47,32 L17,32 Z" Fill="#B9BDC4"/>'
        $frontHair = '<Path Data="M19,20 Q17,6 32,6 Q47,6 45,20 Q39,16 35,11 Q29,20 19,20 Z" Fill="#B9BDC4"/><Path Data="M25,11 Q29,8 33,8" Stroke="#E0E2E6" StrokeThickness="2"/>'
        $glasses = ''
        if ($Index -eq 6) {
            $backHair = '<Path Data="M18,22 L18,15 Q18,5 32,5 Q46,5 46,15 L46,22 L41,19 L23,19 Z" Fill="#A3A7AE"/>'
            $frontHair = '<Path Data="M19,19 L20,12 Q24,5 33,6 Q44,6 45,18 L40,15 L37,11 Q30,17 19,19 Z" Fill="#B9BDC4"/><Path Data="M24,11 Q29,8 34,9" Stroke="#E0E2E6" StrokeThickness="2"/>'
            $glasses = '<Ellipse Canvas.Left="22" Canvas.Top="18" Width="9" Height="8" Stroke="#465566" StrokeThickness="1.7"/><Ellipse Canvas.Left="33" Canvas.Top="18" Width="9" Height="8" Stroke="#465566" StrokeThickness="1.7"/><Path Data="M31,21 L33,21 M19,20 L22,21 M42,21 L45,20" Stroke="#465566" StrokeThickness="1.7"/>'
        } elseif ($Index -eq 8) {
            $backHair = '<Path Data="M17,30 Q10,28 14,22 Q9,16 15,12 Q13,5 21,5 Q24,-1 30,3 Q36,-2 41,4 Q49,2 49,10 Q56,13 51,20 Q56,26 48,30 L42,32 L21,32 Z" Fill="#B9BDC4"/>'
            $frontHair = '<Path Data="M17,20 Q13,14 19,10 Q18,4 25,7 Q29,2 33,7 Q39,3 43,9 Q50,8 48,16 Q49,21 43,21 Q39,20 39,15 Q34,19 30,14 Q25,19 21,16 Q21,21 17,20 Z" Fill="#B9BDC4"/><Path Data="M18,12 Q16,8 22,8 M25,8 Q28,4 31,8 M35,8 Q39,5 41,10 M44,12 Q49,12 46,16 M15,23 Q12,26 17,27" Stroke="#E0E2E6" StrokeThickness="1.8"/>'
        }
        $shape = $backHair +

            '<Path Data="M27,49 L26,59 M37,49 L38,59" Stroke="#536E80" StrokeThickness="6"/>' +
            '<Path Data="M23,35 L13,44 M41,35 L51,44" Stroke="#E9AD79" StrokeThickness="6"/>' +
            '<Path Data="M24,31 Q32,28 40,31 L46,51 Q32,55 18,51 Z" Fill="' + $dress + '"/>' +
            '<Ellipse Canvas.Left="20" Canvas.Top="9" Width="24" Height="23" Fill="#E9AD79"/>' +
            $frontHair +

            '<Path Data="M27,22 L27,23 M37,22 L37,23 M27,26 Q32,31 37,26" Stroke="#50372F" StrokeThickness="1.8"/>' +
            $glasses + '<Path Data="M27,32 Q32,38 37,32" Stroke="#F8EEE5" StrokeThickness="2.5"/>' +
            '<Ellipse Canvas.Left="19" Canvas.Top="25" Width="3" Height="3" Fill="#F8EEE5"/><Ellipse Canvas.Left="42" Canvas.Top="25" Width="3" Height="3" Fill="#F8EEE5"/>'
    }
    if ($Index -eq 6) {
        # GaGa: angled grey bob, glasses, yellow shirt, brown pants and pickleball gear.
        $shape = '<Path Data="M17,18 Q15,3 32,3 Q47,3 47,16 L44,27 L39,25 L21,29 L16,31 Z" Fill="#A3A7AE"/>' +
            '<Path Data="M23,44 L41,44 L41,59 L34,59 L32,49 L30,59 L23,59 Z" Fill="#80593E"/>' +
            '<Path Data="M23,35 L14,43 M41,35 L51,43" Stroke="#E9AD79" StrokeThickness="6"/>' +
            '<Path Data="M24,31 Q32,28 40,31 L44,38 L39,41 L40,46 L24,46 L25,41 L20,38 Z" Fill="#F5C447"/>' +
            '<Ellipse Canvas.Left="20" Canvas.Top="9" Width="24" Height="23" Fill="#E9AD79"/>' +
            '<Path Data="M17,20 Q15,5 32,4 Q43,3 46,14 L43,19 L38,11 Q31,19 22,20 L18,29 Z" Fill="#B9BDC4"/>' +
            '<Path Data="M21,14 Q27,7 35,7 M20,18 Q28,13 34,9" Stroke="#E0E2E6" StrokeThickness="1.7"/>' +
            '<Path Data="M27,22 L27,23 M37,22 L37,23 M27,26 Q32,31 37,26" Stroke="#50372F" StrokeThickness="1.8"/>' +
            $glasses +
            '<Path Data="M51,40 L51,48" Stroke="#3E4955" StrokeThickness="4"/>' +
            '<Path Data="M45,24 Q51,21 57,24 L59,34 Q58,39 53,40 L49,40 Q44,39 43,34 Z" Fill="#548EAC" Stroke="#334F66" StrokeThickness="1.5"/>' +
            '<Path Data="M46,29 L56,29 M47,32 L57,32" Stroke="#BBD9E5" StrokeThickness="1.5"/>' +
            '<Ellipse Canvas.Left="4" Canvas.Top="34" Width="13" Height="13" Fill="#D8E858" Stroke="#8C9A38" StrokeThickness="1"/>' +
            '<Ellipse Canvas.Left="8" Canvas.Top="37" Width="2" Height="2" Fill="#829235"/><Ellipse Canvas.Left="12" Canvas.Top="39" Width="2" Height="2" Fill="#829235"/><Ellipse Canvas.Left="8" Canvas.Top="42" Width="2" Height="2" Fill="#829235"/>'
    }
    $xml = '<Viewbox xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Width="64" Height="64"><Canvas Width="64" Height="64">' + $shape + '</Canvas></Viewbox>'
    return [Windows.Markup.XamlReader]::Parse($xml)
}














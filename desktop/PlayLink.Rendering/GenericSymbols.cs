using System.Globalization;
using System.Windows.Markup;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PlayLink.Rendering;

public sealed record GenericSymbol(string Id, string Label, string Category, string Xaml);

/// <summary>Original editable PlayLink vector recipes. No external fonts, emoji artwork or symbol collections.</summary>
public static partial class GenericSymbols
{
    private const string Ink = "#294C4B", Blue = "#80B9D0", Green = "#83B79B", Gold = "#EDB35D", Red = "#E58E87", Purple = "#ADA0CD", Skin = "#D9A078", Cream = "#F6E6C6";
    private static string N(double n) => n.ToString("0.###", CultureInfo.InvariantCulture);
    private static string P(string d, string fill = "Transparent", string stroke = Ink, double width = 2.5) => $"<Path Data=\"{d}\" Fill=\"{fill}\" Stroke=\"{stroke}\" StrokeThickness=\"{N(width)}\" StrokeStartLineCap=\"Round\" StrokeEndLineCap=\"Round\" StrokeLineJoin=\"Round\"/>";
    private static string E(double x, double y, double w, double h, string fill, string stroke = Ink, double width = 2) => $"<Ellipse Canvas.Left=\"{N(x)}\" Canvas.Top=\"{N(y)}\" Width=\"{N(w)}\" Height=\"{N(h)}\" Fill=\"{fill}\" Stroke=\"{stroke}\" StrokeThickness=\"{N(width)}\"/>";
    private static string R(double x, double y, double w, double h, string fill, double radius = 4) => $"<Rectangle Canvas.Left=\"{N(x)}\" Canvas.Top=\"{N(y)}\" Width=\"{N(w)}\" Height=\"{N(h)}\" RadiusX=\"{N(radius)}\" RadiusY=\"{N(radius)}\" Fill=\"{fill}\" Stroke=\"{Ink}\" StrokeThickness=\"2\"/>";
    private static string Group(string drawing, double x = 0, double y = 0, double scale = 1) => $"<Canvas><Canvas.RenderTransform><TransformGroup><ScaleTransform ScaleX=\"{N(scale)}\" ScaleY=\"{N(scale)}\"/><TranslateTransform X=\"{N(x)}\" Y=\"{N(y)}\"/></TransformGroup></Canvas.RenderTransform>{drawing}</Canvas>";
    private static string Heart(double x = 0, double y = 0, double scale = 1) => Group(P("M32,54 C-1,33 7,8 22,12 Q29,12 32,20 Q38,6 50,13 C67,25 49,44 32,54 Z", Red), x, y, scale);
    private static string Sun() => E(21,21,22,22,Gold) + P("M32,6 L32,13 M32,51 L32,58 M6,32 L13,32 M51,32 L58,32 M13,13 L18,18 M46,46 L51,51 M13,51 L18,46 M46,18 L51,13", stroke:Gold, width:4);
    private static string Cloud() => P("M12,43 C-1,42 1,24 14,25 C12,7 40,3 45,23 C64,18 67,43 52,44 Z", "#EFF5F3");
    private static string Person(string pose = "stand", string shirt = Green)
    {
        var arms = pose switch { "up" => "M23,33 L12,18 M41,33 L53,18", "wave" => "M23,33 L12,25 L12,14 M41,33 L51,44", "hold" => "M23,33 L17,43 L29,43 M41,33 L47,43 L35,43", "point" => "M23,33 L13,44 M41,33 L56,27", "hug" => "M23,33 L35,42 M41,33 L27,43", _ => "M23,33 L13,43 M41,33 L51,43" };
        return P("M27,47 L25,59 M37,47 L39,59", stroke:Ink, width:5) + P(arms, stroke:Skin, width:6) + P("M23,30 Q32,27 41,30 L43,48 L21,48 Z",shirt) + E(21,5,22,23,Skin) + P("M23,14 Q21,4 32,4 Q44,4 42,14 L36,10 L30,13 L25,11 Z",Ink) + P("M27,18 L27,19 M37,18 L37,19 M28,23 Q32,26 36,23",width:1.6);
    }
    private static string Face(int i)
    {
        var mouth = i switch { 0 => "M21,38 Q32,52 43,38", 1 => "M21,46 Q32,33 43,46", 2 => "M23,43 L41,43", 3 => "M27,41 Q32,35 37,41 Q37,49 32,49 Q27,49 27,41", 4 => "M24,43 Q32,47 40,43", 5 => "M25,43 L39,43", 6 => "M24,41 Q32,36 40,41", 7 => "M23,39 Q32,53 41,39 Z", 8 => "M25,43 Q32,39 39,43", 9 => "M23,39 L41,39 Q40,51 32,51 Q24,51 23,39 Z", 10 => "M26,42 Q32,47 38,42", _ => "M23,43 L29,40 L35,44 L41,40" };
        var eyes = i is 4 or 5 or 10 ? P("M20,29 Q24,33 28,29 M36,29 Q40,33 44,29") : E(22,27,4,5,Ink) + E(38,27,4,5,Ink);
        var extras = i switch { 1 => P("M18,35 Q12,43 18,46 Q24,44 18,35 Z",Blue), 2 => P("M19,20 L28,24 M36,24 L45,20",width:3), 3 => E(19,19,10,3,Ink)+E(36,19,10,3,Ink), 5 => P("M8,11 L18,11 L8,21 L18,21",stroke:Purple), 6 => P("M18,22 L28,19 M36,19 L46,22"), 8 => P("M46,34 Q39,44 46,47 Q53,44 46,34 Z",Blue), 9 => P("M15,20 Q23,14 29,20 M35,20 Q43,14 49,20"), 11 => P("M18,21 L28,23 M36,23 L46,21"), _ => "" };
        return E(9,7,46,50,Skin) + eyes + P(mouth, i is 7 or 9 ? Ink : "Transparent") + extras;
    }
    private static string Fruit(int i) => i switch
    {
        0 => P("M32,17 C4,4 5,46 22,55 Q32,59 38,54 C57,59 64,10 43,14 Z",Red)+P("M32,18 L35,6 M35,10 Q47,1 51,9 Q43,18 35,10 Z",Green),
        1 => P("M12,12 Q16,43 49,43 L57,35 Q50,64 23,53 Q6,45 7,23 Z",Gold)+P("M12,16 Q17,47 49,46"),
        2 => E(10,14,44,44,Gold)+P("M32,15 L32,6 M33,11 Q48,1 49,13 Q39,19 33,11 Z",Green),
        3 => string.Concat(new[]{(20,12),(34,12),(13,24),(27,24),(41,24),(20,36),(34,36),(27,48)}.Select(p=>E(p.Item1,p.Item2,14,14,Purple)))+P("M30,11 Q25,2 42,4",stroke:Green),
        4 => P("M10,19 Q6,37 32,58 Q59,36 54,19 Z",Red)+P("M10,19 L22,9 L29,17 L35,7 L40,17 L54,19 L43,26 L31,20 L21,26 Z",Green)+P("M22,33 L23,35 M36,31 L37,33 M29,43 L30,45 M43,39 L44,41",stroke:Cream),
        5 => P("M7,23 L57,23 Q53,60 32,60 Q10,57 7,23 Z",Green)+P("M12,24 L52,24 Q48,51 32,53 Q16,50 12,24 Z",Red)+P("M22,31 L23,35 M39,31 L38,35 M31,42 L31,46"),
        6 => P("M26,13 Q21,21 19,28 C-4,52 14,61 32,58 C57,61 64,42 44,28 Q39,22 38,13 Z",Green)+P("M31,14 L35,4"),
        7 => E(13,20,38,38,Gold)+P("M18,22 L47,51 M15,35 L35,56 M30,20 L51,40 M16,48 L43,22 M28,56 L51,32",stroke:Cream)+P("M27,22 L16,5 L29,10 L34,1 L38,12 L51,6 L42,23 Z",Green),
        8 => E(5,32,24,24,Red)+E(35,32,24,24,Red)+P("M18,33 Q21,5 34,5 Q42,8 47,33 M34,7 Q50,1 53,13 Q42,15 34,7 Z",Green),
        9 => E(8,12,48,46,"#BF9067")+E(13,17,38,36,Green)+E(26,27,12,15,Cream)+P("M20,25 L23,28 M42,25 L39,28 M20,43 L24,40 M42,43 L39,40 M31,21 L31,25 M31,45 L31,49"),
        10 => P("M7,34 Q12,10 32,13 Q53,11 57,32 Q51,55 31,52 Q12,55 7,34 Z",Gold)+P("M15,34 Q20,20 34,21",stroke:Cream,width:4),
        _ => P("M32,5 C18,12 5,32 9,46 C13,65 52,63 56,46 C60,32 45,10 32,5 Z",Green)+P("M32,13 C19,23 15,35 16,44 C18,54 47,54 48,44 C49,35 42,22 32,13 Z",Cream)+E(23,32,19,20,"#B48963")
    };
    private static string Food(int i) => i switch
    {
        0 => P("M12,54 L12,28 C-3,18 16,6 32,8 C51,6 67,20 52,28 L52,54 Z",Gold)+R(18,26,28,22,Cream),
        1 => P("M10,22 L53,22 L55,29 L8,29 Z",Gold)+P("M10,31 L52,31 L49,36 L13,36 Z",Green)+R(10,37,43,7,Red)+P("M8,46 L55,46 L51,54 L12,54 Z",Gold),
        2 => P("M8,13 Q31,2 56,13 L33,58 Z",Gold)+P("M12,18 L51,18 L33,51 Z",Cream)+E(23,22,9,9,Red)+E(35,33,8,8,Red),
        3 => E(8,34,48,22,Blue)+P("M12,36 Q14,20 22,31 Q24,11 31,29 Q35,12 42,30 Q49,20 53,36 Z",Cream),
        4 => P("M8,33 L56,33 Q52,58 32,58 Q12,58 8,33 Z",Blue)+E(8,27,48,14,Gold)+P("M20,25 Q13,16 20,8 M33,23 Q26,14 33,6 M46,25 Q39,16 46,8",stroke:Red),
        5 => E(7,11,50,47,"#F5F3E9")+E(23,25,22,21,Gold),
        6 => P("M8,25 L54,9 L54,53 L8,53 Z",Gold)+E(21,31,9,9,Cream)+E(43,38,7,7,Cream)+E(43,19,6,6,Cream),
        7 => P("M7,31 Q31,6 56,30 L56,52 L8,52 Z",Gold)+P("M12,29 Q31,14 52,29 L52,36 Q43,28 37,37 Q28,29 22,37 L12,33 Z",Green)+E(20,25,9,8,Red)+E(36,25,9,8,Red),
        8 => E(10,10,44,45,Gold)+string.Concat(new[]{(20,20),(37,18),(28,33),(16,39),(41,39)}.Select(p=>E(p.Item1,p.Item2,6,6,"#775347"))),
        9 => P("M14,30 L50,30 L32,61 Z",Gold)+P("M9,29 C3,14 19,6 30,14 C42,0 62,14 54,29 Z",Red)+P("M21,39 L39,48 M43,39 L25,48",stroke:Cream),
        10 => R(10,27,44,28,Purple)+P("M9,27 Q13,14 21,21 Q26,8 34,19 Q43,11 54,26 Z",Cream)+P("M32,17 L32,7",stroke:Red,width:4)+E(29,1,6,8,Gold),
        _ => E(8,15,48,37,Gold)+P("M10,29 L54,29 M10,37 L54,37",stroke:Cream,width:5)
    };
    private static string Drinks(int i)
    {
        if (i == 0) return P("M13,8 L51,8 L47,57 L17,57 Z",Blue)+P("M17,30 Q26,24 33,30 Q43,35 48,29",stroke:"#EAF6F8",width:3);
        if (i == 1) return P("M17,18 L40,18 L48,29 L48,58 L17,58 Z",Cream)+P("M17,18 L24,5 L42,5 L40,18 M40,18 L42,5 L49,17 L48,29",Blue)+R(24,32,18,16,Blue);
        if (i == 2) return R(15,20,32,38,Gold)+P("M15,20 L21,10 L47,10 L47,20 Z",Cream)+P("M32,28 L32,4 L49,4",stroke:Green,width:4)+E(24,34,15,15,Red);
        if (i == 3) return P("M20,18 L20,10 L43,10 L43,18 Q48,23 48,31 L48,55 Q32,62 16,55 L16,31 Q16,23 20,18 Z",Blue)+R(20,3,23,8,Green)+R(18,29,28,16,Cream);
        if (i == 4) return P("M14,18 L47,18 L43,57 L18,57 Z",Red)+P("M32,30 L37,4 L51,4",stroke:Green,width:4)+E(20,33,6,6,Cream);
        if (i == 5) return P("M12,22 L46,22 L44,51 Q28,59 14,51 Z",Purple)+P("M46,27 Q65,23 57,42 L45,44",stroke:Purple,width:5)+P("M24,16 Q18,10 24,4 M36,16 Q30,10 36,4",stroke:Gold);
        if (i == 6) return P("M12,23 L46,23 L44,51 Q28,59 14,51 Z",Cream)+P("M46,28 Q63,24 57,43 L45,44",stroke:Gold,width:5)+E(13,20,32,9,"#98705B")+R(23,20,9,6,Cream,2);
        if (i == 7) return P("M12,13 L51,13 L46,57 L17,57 Z",Gold)+E(23,28,18,18,Cream)+P("M32,28 L32,46 M23,37 L41,37",stroke:Gold)+P("M43,23 L49,3",stroke:Green,width:4);
        if (i == 8) return P("M13,13 L51,13 L47,57 L17,57 Z",Blue)+R(19,25,11,11,"#E5F4F4",2)+R(33,37,11,11,"#E5F4F4",2)+P("M18,17 L45,17",stroke:Cream);
        if (i == 9) return R(16,18,32,40,Cream,10)+R(21,11,22,8,Gold)+P("M26,11 L26,6 Q32,-1 38,6 L38,11 Z",Skin)+P("M20,30 L27,30 M20,39 L27,39 M20,48 L27,48",stroke:Blue);
        if (i == 10) return P("M13,20 L49,20 L44,54 L18,54 Z",Blue)+P("M13,26 Q1,24 6,40 L16,43 M49,26 Q63,24 58,40 L46,43",stroke:Blue,width:5)+R(11,14,40,8,Green)+R(25,6,13,10,Green);
        return P("M17,20 L45,20 L48,58 L14,58 Z",Green)+E(14,15,34,10,Gold)+P("M32,29 L36,4",stroke:Purple,width:4)+E(24,33,15,15,Red);
    }
    private static string Clothes(int i) => i switch
    {
        0 => P("M22,10 L12,14 L3,29 L16,35 L20,28 L20,56 L46,56 L46,28 L50,35 L62,29 L52,14 L42,10 Q32,22 22,10 Z",Green),
        1 => P("M16,6 L49,6 L52,57 L36,57 L32,30 L27,57 L11,57 Z",Blue)+P("M16,17 L49,17 M32,8 L32,23"),
        2 => P("M23,7 L41,7 L45,24 L57,56 L7,56 L20,24 Z",Purple)+P("M21,25 L44,25",stroke:Cream,width:4),
        3 => P("M8,29 L20,29 L31,39 L52,41 Q62,43 58,54 L7,54 Z",Blue)+P("M10,48 L57,48 M28,34 L23,40 M35,38 L31,43",stroke:Cream,width:3),
        4 => P("M22,8 L45,8 L44,39 L54,46 Q61,56 48,59 L27,50 L17,37 Z",Gold)+P("M22,19 L44,19",stroke:Cream,width:5),
        5 => P("M11,39 Q8,8 32,8 Q55,8 53,39 Z",Blue)+P("M5,40 Q32,30 59,40 L59,47 L5,47 Z",Gold),
        6 => P("M24,9 L39,9 L52,18 L52,56 L12,56 L12,18 Z",Red)+P("M32,10 L32,55 M24,9 L19,22 L32,28 L44,22 L39,9 M18,39 L25,39 M39,39 L46,39"),
        7 => R(14,18,36,40,Blue,9)+P("M23,18 L23,8 Q32,2 41,8 L41,18",stroke:Gold,width:5)+R(20,36,24,15,Gold)+P("M10,29 L10,48 M54,29 L54,48",stroke:Blue,width:5),
        8 => P("M17,9 Q32,2 47,9 L42,22 L32,27 L22,22 Z",Purple)+P("M22,21 L35,25 L28,58 L14,52 Z",Purple)+P("M38,23 L47,19 L53,48 L42,52 Z",Gold)+P("M17,46 L29,51 M42,41 L51,39",stroke:Cream,width:4),
        9 => E(5,22,23,22,"#DDECF0")+E(36,22,23,22,"#DDECF0")+P("M28,31 Q32,26 36,31 M5,29 L1,22 M59,29 L63,22",width:3),
        10 => P("M14,39 L7,28 Q6,23 11,22 L19,28 L19,11 Q23,4 27,12 L27,23 L29,6 Q34,1 36,9 L36,23 L39,10 Q44,6 47,13 L44,28 L48,21 Q55,16 56,24 L49,45 L45,58 L19,58 Z",Green),
        _ => P("M17,6 L46,6 L46,39 L56,45 L57,56 L12,56 L12,43 L19,38 Z",Gold)+P("M17,17 L46,17 M13,49 L56,49",stroke:Blue,width:4)
    };
    private static string Animal(int i)
    {
        if (i == 4) return P("M13,32 Q30,8 49,32 Q30,56 13,32 Z",Blue)+P("M13,32 L3,18 L3,46 Z",Gold)+E(38,26,4,4,Ink)+P("M29,24 L29,39",stroke:Cream);
        if (i == 5) return E(15,18,36,31,Gold)+P("M48,28 L62,34 L49,39 Z",Red)+P("M19,32 Q29,22 39,35 Q27,47 19,32 Z",Blue)+E(39,24,4,4,Ink)+P("M25,49 L23,57 M40,49 L42,57");
        if (i == 6) return P("M32,30 C6,1 -2,29 17,34 C-1,57 25,64 32,39 C41,66 65,57 47,34 C69,25 57,1 32,30 Z",Purple)+P("M32,23 L32,46 M31,25 L24,15 M33,25 L40,15",width:3)+E(14,20,9,12,Gold)+E(42,20,9,12,Gold);
        if (i == 7) return E(11,25,43,26,Green)+E(46,29,16,16,Green)+E(8,46,12,8,Green)+E(38,46,12,8,Green)+P("M18,29 L32,45 L46,29 M18,45 L32,29 L46,45",stroke:Gold)+E(56,34,3,3,Ink);
        if (i == 8) return E(10,19,43,34,Blue)+E(41,14,19,23,Blue)+P("M52,31 L53,48 Q63,54 60,40",stroke:Blue,width:9)+E(35,20,15,23,Blue)+P("M17,47 L17,59 M39,47 L39,59",stroke:Blue,width:8)+E(52,21,3,3,Ink);
        if (i == 9) return E(7,3,51,56,Gold)+E(16,13,33,37,Skin)+P("M21,26 L24,26 M40,26 L43,26 M28,34 L36,34 L32,39 Z",Ink)+P("M32,39 Q23,47 21,39 M32,39 Q41,47 43,39");
        if (i == 10) return E(10,19,44,38,Green)+E(10,9,18,19,Green)+E(37,9,18,19,Green)+E(16,14,6,7,Ink)+E(43,14,6,7,Ink)+P("M19,39 Q32,52 45,39");
        if (i == 11) return E(11,19,42,39,Cream)+P("M13,26 L6,8 L24,17 M40,17 L58,8 L51,27 Z",Cream)+E(14,30,9,13,Ink)+E(40,23,9,13,Ink)+E(20,40,25,15,Skin)+E(25,45,4,4,Ink)+E(36,45,4,4,Ink);
        var color = i == 1 ? Gold : i == 2 ? Cream : i == 3 ? "#BB9476" : "#BB9270";
        var ears = i switch { 1 => P("M13,24 L10,3 L28,15 M38,15 L54,3 L52,26 Z",color), 2 => E(15,0,12,32,color)+E(38,0,12,32,color), 3 => E(8,9,18,18,color)+E(39,9,18,18,color), _ => P("M18,17 Q2,9 4,39 Q13,49 20,29 M44,17 Q61,9 61,38 Q53,49 44,29 Z",color) };
        return ears+E(12,15,42,43,color)+E(22,28,4,5,Ink)+E(39,28,4,5,Ink)+E(28,37,9,6,Ink)+P("M32,43 L32,47 M24,47 Q32,53 41,47")+(i == 1 ? P("M8,38 L22,40 M7,45 L22,44 M43,40 L59,38 M43,44 L60,45") : "");
    }
    private static string Play(int i) => i switch
    {
        0 => E(7,7,50,50,Red)+P("M9,24 Q32,40 55,24 M32,8 Q17,31 32,56 M32,8 Q47,31 32,56",stroke:Cream,width:3),
        1 => R(6,33,25,25,Blue)+R(34,33,25,25,Gold)+R(20,6,25,25,Green),
        2 => P("M8,10 L25,10 C19,-1 42,-1 35,10 L53,10 L53,26 C65,20 65,44 53,37 L53,55 L35,55 C42,43 19,43 25,55 L8,55 L8,37 C20,44 20,20 8,26 Z",Green),
        3 => E(6,8,17,17,"#BF9472")+E(42,8,17,17,"#BF9472")+E(15,13,35,27,"#BF9472")+E(15,34,35,27,"#BF9472")+E(23,38,19,19,Cream)+E(24,23,4,4,Ink)+E(39,23,4,4,Ink)+E(29,28,7,5,Ink),
        4 => E(16,12,33,34,Skin)+P("M20,44 L45,44 L52,60 L12,60 Z",Purple)+P("M20,20 L14,5 L26,11 M45,20 L52,5 L39,11",Gold)+E(25,25,4,4,Ink)+E(37,25,4,4,Ink)+P("M27,35 Q32,40 38,35"),
        5 => E(6,26,19,19,"#D9EDEF")+E(31,4,27,27,"#D9EDEF")+E(37,39,17,17,"#D9EDEF")+P("M11,32 L16,29 M38,12 L44,9 M42,44 L46,43",stroke:Blue),
        6 => P("M32,4 L54,25 L32,47 L10,25 Z",Gold)+P("M32,4 L32,47 M10,25 L54,25 M32,47 Q49,51 39,62",stroke:Red)+P("M40,53 L47,49 L47,58 Z",Blue),
        7 => R(9,25,46,28,Red,8)+P("M12,27 Q32,40 52,27 M12,51 Q32,38 52,51",stroke:Cream)+P("M13,5 L31,23 M51,5 L34,23",stroke:Gold,width:5),
        8 => P("M19,8 L19,48 M45,8 L45,48",stroke:Blue,width:3)+P("M11,48 Q32,55 53,48 L50,55 L14,55 Z",Gold)+P("M6,6 L58,6",stroke:Green,width:5),
        9 => P("M12,57 L12,10 L30,10 L30,57 M12,25 L30,25 M12,40 L30,40",stroke:Blue,width:4)+P("M29,11 Q35,44 58,49 L58,58 Q30,58 22,14 Z",Gold),
        10 => P("M7,12 Q20,6 32,14 Q45,6 57,12 L57,53 Q44,47 32,55 Q20,47 7,53 Z",Blue)+P("M32,14 L32,55 M14,23 L25,23 M14,31 L25,31 M39,24 L50,24 M39,32 L50,32",stroke:Cream),
        _ => R(8,18,48,31,Purple,10)+P("M17,28 L17,40 M11,34 L23,34",stroke:Cream,width:4)+E(38,27,6,6,Gold)+E(46,35,6,6,Red)
    };
    private static string Place(int i)
    {
        if (i == 3) return P("M10,58 L10,27 L32,6 L54,27 L54,58 Z",Green)+P("M6,28 L32,3 L58,28",stroke:Gold,width:5)+R(25,35,14,23,Cream)+E(28,13,8,8,Blue);
        if (i == 4) return P("M32,55 L32,29",stroke:"#B58A65",width:7)+E(10,8,44,33,Green)+P("M7,58 L57,58",stroke:Green,width:4);
        if (i == 5) return P("M6,47 Q18,39 32,47 Q46,55 58,47 M6,56 Q18,48 32,56 Q46,64 58,56",stroke:Blue,width:4)+P("M32,43 L32,8 M7,25 Q32,-1 57,25 Z",Gold);
        if (i == 6) return E(8,8,48,48,Blue)+P("M17,32 L47,32 M18,42 L46,42",stroke:Cream,width:4)+P("M21,7 L21,49 M43,7 L43,49",stroke:Ink,width:3);
        if (i == 7) return R(6,17,52,41,Blue)+P("M9,18 L16,7 L49,7 L56,18 Z",Gold)+R(11,30,18,23,Cream)+R(35,30,18,23,Cream)+P("M16,35 L23,35 M16,42 L23,42 M40,35 L47,35 M40,42 L47,42");
        if (i == 8) return R(6,10,52,48,Purple)+R(15,19,34,25,Blue)+P("M12,51 L52,51",stroke:Gold,width:6);
        if (i == 9) return P("M6,58 L6,28 L19,28 L19,12 L45,12 L45,28 L58,28 L58,58 Z",Blue)+R(27,39,11,19,Cream)+P("M19,21 L45,21 M13,37 L13,44 M51,37 L51,44",stroke:Cream,width:4);
        if (i == 10) return P("M5,57 L31,6 L59,57 Z",Green)+P("M31,6 L31,57 L46,57 Z",Cream)+P("M10,57 L54,57",width:3);
        if (i == 11) return P("M8,58 L8,16 L56,16 L56,58 Z",Gold)+P("M5,16 L32,3 L59,16 Z",Red)+P("M18,24 L18,50 M32,24 L32,50 M46,24 L46,50",stroke:Cream,width:7);
        var fill = i == 1 ? Gold : i == 2 ? "#E7EFF1" : Red;
        return P("M9,28 L9,58 L55,58 L55,28 Z",fill)+P("M5,29 L32,5 L59,29 Z",i == 1 ? Red : Blue)+R(26,39,13,19,Cream)+R(14,32,8,11,Blue)+R(43,32,8,11,Blue)+(i == 2 ? P("M32,15 L32,29 M25,22 L39,22",stroke:Red,width:4) : i == 1 ? P("M32,5 L32,1 L45,1 L45,8 L32,8",Green) : "");
    }
    private static string Transport(int i)
    {
        if (i == 3) return E(3,31,24,24,Blue)+E(37,31,24,24,Blue)+P("M15,43 L26,21 L43,43 L15,43 L33,21 L46,21 M43,43 L46,12 L54,12 M22,20 L32,20",stroke:Ink,width:3);
        if (i == 4) return P("M7,39 L16,39 L31,6 Q35,2 38,7 L37,30 L57,38 L57,44 L37,41 L37,54 L44,59 L44,62 L31,59 L20,62 L20,58 L27,52 L26,41 L7,44 Z",Blue);
        if (i == 5) return P("M7,40 L57,40 L47,56 L18,56 Z",Red)+P("M32,39 L32,5 L51,33 L32,33 Z",Cream)+P("M28,12 L12,33 L28,33 Z",Blue)+P("M5,59 Q17,53 29,59 Q42,53 59,59",stroke:Blue);
        if (i == 6) return P("M23,44 L23,20 Q32,-2 41,20 L41,44 Z",Cream)+P("M23,33 L13,46 L13,55 L24,48 M41,33 L51,46 L51,55 L40,48",Red)+E(27,21,10,10,Blue)+P("M26,48 L32,63 L38,48 Z",Gold);
        if (i == 7) return R(8,21,40,21,Green,10)+E(31,25,13,12,Blue)+P("M12,24 L3,13 L2,34 L12,35 M32,20 L32,8 M10,8 L55,8 M12,48 L50,48 M19,42 L19,48 M42,42 L42,48",stroke:Ink,width:3);
        if (i == 8) return E(6,39,12,12,Ink)+E(47,39,12,12,Ink)+P("M12,44 L49,44 L45,12 L53,12",stroke:Blue,width:5);
        if (i == 9) return E(12,30,30,30,Blue)+P("M32,12 L32,39 L47,39 L55,53 M32,24 L47,24",stroke:Ink,width:5)+E(26,2,13,13,Skin);
        if (i == 10) return E(7,5,50,35,Purple)+P("M14,33 L24,49 M50,33 L40,49 M32,40 L32,49",stroke:Gold)+R(22,48,20,13,Gold)+P("M32,7 Q17,23 32,39 Q47,23 32,7",stroke:Cream);
        if (i == 11) return E(5,33,15,16,Ink)+E(44,33,15,16,Ink)+P("M6,33 L58,33 L53,40 L11,40 Z",Green)+P("M13,24 L51,24",stroke:Gold,width:5);
        var fill = i == 1 ? Gold : i == 2 ? Green : Red;
        return R(5,22,54,28,fill)+ (i == 0 ? P("M14,22 L22,9 L44,9 L53,22 Z",Blue) : R(10,11,44,19,Blue)) + E(12,42,12,12,Ink)+E(43,42,12,12,Ink)+P("M13,28 L23,28 M31,16 L31,29 M42,16 L42,29",stroke:Cream,width:3)+(i == 2 ? P("M7,59 L57,59 M14,54 L14,62 M48,54 L48,62",stroke:Ink) : "");
    }
    private static string Weather(int i) => i switch
    {
        0 => Sun(), 1 => Cloud(), 2 => Cloud()+P("M15,49 L11,58 M31,49 L27,58 M47,49 L43,58",stroke:Blue,width:3),
        3 => Group(Cloud(),0,-7)+P("M15,41 L15,58 M8,45 L22,54 M8,54 L22,45 M45,41 L45,58 M38,45 L52,54 M38,54 L52,45",stroke:Blue),
        4 => Group(Cloud(),0,-7)+P("M31,33 L20,48 L31,48 L26,62 L45,41 L34,41 L40,33 Z",Gold),
        5 => P("M5,20 L44,20 Q58,20 52,9 Q45,2 39,10 M5,32 L54,32 M5,44 L39,44 Q52,44 46,55 Q39,62 34,54",stroke:Blue,width:4),
        6 => P("M8,54 A24,24 0 0 1 56,54",stroke:Red,width:7)+P("M16,54 A16,16 0 0 1 48,54",stroke:Gold,width:6)+P("M23,54 A9,9 0 0 1 41,54",stroke:Green,width:5),
        7 => P("M39,5 C9,5 3,40 26,55 Q49,65 59,42 C28,51 19,20 39,5 Z",Gold)+P("M51,6 L53,13 L60,15 L53,18 L51,25 L48,18 L42,15 L48,13 Z",Purple),
        8 => P("M32,4 L39,23 L60,24 L44,37 L49,58 L32,47 L15,58 L20,37 L4,24 L25,23 Z",Gold),
        9 => P("M32,4 Q11,31 14,44 C17,64 47,64 50,44 Q53,31 32,4 Z",Blue)+P("M23,37 Q17,46 26,51",stroke:Cream,width:4),
        10 => R(25,5,14,38,Cream,7)+E(20,37,24,24,Red)+P("M32,43 L32,13",stroke:Red,width:5)+P("M42,16 L49,16 M42,26 L49,26"),
        _ => R(25,5,14,38,Cream,7)+E(20,37,24,24,Blue)+P("M32,43 L32,31",stroke:Blue,width:5)+P("M9,9 L9,25 M3,13 L15,21 M3,21 L15,13",stroke:Blue)
    };
    private static string Body(int i) => i switch
    {
        0 => E(12,6,40,51,Skin)+P("M13,23 Q9,5 32,5 Q55,5 52,23 L43,16 L32,20 L22,15 Z",Ink)+E(23,28,4,5,Ink)+E(38,28,4,5,Ink)+P("M25,43 Q32,48 40,43"),
        1 => P("M4,32 Q31,2 60,32 Q31,62 4,32 Z",Cream)+E(21,19,26,26,Blue)+E(29,25,12,14,Ink)+E(31,25,4,4,"White"),
        2 => P("M19,40 C1,4 50,-5 51,24 Q50,34 37,42 Q34,60 22,56 Q15,53 19,40 Z",Skin)+P("M23,34 Q13,11 35,13 Q48,17 34,31 L29,41"),
        3 => P("M29,8 L18,42 Q19,52 30,46 Q42,54 48,42 L36,8",Skin)+P("M23,42 Q27,38 30,43 M34,43 Q38,38 42,42"),
        4 => P("M7,30 Q20,16 31,24 Q43,16 57,30 Q47,52 32,51 Q17,51 7,30 Z",Red)+P("M9,31 Q32,37 55,31",stroke:Ink)+P("M19,33 L45,33 L42,39 L22,39 Z",Cream),
        5 => P("M17,9 Q23,3 32,9 Q44,2 50,12 Q56,21 48,35 L43,57 Q35,61 32,42 Q29,61 21,57 L17,35 Q7,18 17,9 Z",Cream),
        6 => P("M18,41 L9,29 Q8,22 14,24 L22,31 L20,11 Q24,5 28,13 L29,27 L30,6 Q35,1 38,9 L37,27 L41,11 Q46,5 49,13 L45,30 L51,23 Q57,19 59,26 L49,47 L45,58 L22,58 Z",Skin),
        7 => E(8,8,13,17,Skin)+E(23,5,11,14,Skin)+E(37,9,10,13,Skin)+E(49,15,9,12,Skin)+P("M17,28 Q36,18 49,31 Q48,42 37,48 Q33,64 20,59 Q8,54 12,43 Z",Skin),
        8 => P("M13,56 L13,39 L27,29 L35,11 Q44,5 49,14 L42,35 L30,46 L30,56 Z",Skin)+P("M19,40 Q28,35 35,39"),
        9 => P("M22,5 L44,5 L38,33 L47,54 Q48,61 36,60 L25,39 L17,31 Z",Skin)+P("M20,30 L37,33"),
        10 => Group(Person("stand",Gold),-1,0,1)+E(23,34,19,12,Red,"Transparent"),
        _ => Heart()
    };
    private static string Care(int i) => i switch
    {
        0 => R(11,28,42,22,Blue,8)+P("M18,27 L18,13 Q18,6 28,7 M18,17 L29,17",stroke:Ink,width:3)+E(21,2,10,10,Cream)+E(37,10,13,13,Cream)+E(47,2,8,8,Cream),
        1 => P("M8,25 L57,25 L53,47 Q32,59 12,47 Z",Blue)+P("M14,48 L12,57 M49,49 L52,57 M15,24 L15,9 Q21,2 29,10",stroke:Ink,width:3),
        2 => P("M14,20 L14,8 Q33,-1 43,11 M38,12 L53,18 L48,26 L32,18 Z",Blue)+P("M37,30 L33,38 M48,32 L44,40 M28,29 L24,37 M24,43 L20,51 M36,45 L32,53",stroke:Blue,width:3),
        3 => R(12,9,17,30,Blue)+P("M14,36 L55,36 Q51,49 41,49 L44,58 L24,58 L26,47 Z",Cream)+E(17,31,39,12,"White")+P("M17,17 L23,17",stroke:Ink,width:3),
        4 => P("M14,52 L42,23",stroke:Blue,width:9)+R(33,7,20,21,Cream,3)+P("M38,10 L38,24 M44,10 L44,24 M50,10 L50,24",stroke:Green,width:3),
        5 => P("M12,49 L44,17",stroke:Gold,width:9)+P("M31,9 L55,33 M35,5 L59,29 M27,13 L51,37",stroke:Ink,width:3),
        6 => R(13,12,39,43,Blue,7)+P("M20,22 L44,22 M20,31 L44,31 M20,40 L44,40",stroke:Cream,width:4),
        7 => R(8,17,48,40,Green)+P("M17,16 L17,8 L47,8 L47,16",stroke:Ink,width:4)+P("M32,26 L32,48 M21,37 L43,37",stroke:Cream,width:6),
        8 => P("M9,26 L26,9 Q32,3 38,9 L55,26 Q61,32 55,38 L38,55 Q32,61 26,55 L9,38 Q3,32 9,26 Z",Skin)+R(23,23,19,19,Cream)+P("M17,23 L20,20 M43,46 L46,43 M20,43 L17,40 M43,20 L46,23"),
        9 => R(17,17,30,41,Purple,7)+R(21,8,22,10,Cream)+P("M24,32 L40,32 M32,24 L32,40",stroke:Cream,width:4),
        10 => P("M9,19 L25,9 L39,9 L55,19 L49,36 L42,32 L43,57 L21,57 L22,32 L15,36 Z",Blue)+E(25,26,5,5,Gold)+E(35,39,5,5,Gold)+P("M26,12 L32,21 L38,12",stroke:Cream),
        _ => R(6,30,52,20,Blue)+R(6,23,19,14,Cream)+P("M6,20 L6,59 M58,30 L58,59",stroke:Ink,width:4)+P("M33,7 L43,7 L33,18 L43,18",stroke:Purple)
    };
    private static string ActionPicture(int i) => i switch
    {
        0 => Person("up",Gold), 1 => Person("wave",Blue), 2 => Person("point",Green), 3 => Person("hug",Red)+Group(Heart(),17,29,.45),
        4 => Group(Person("hold",Purple),0,-3)+Group(Play(10),16,33,.55),
        5 => Group(Person("hold",Blue),-8,0)+Group(Drinks(0),38,27,.4),
        6 => Group(Person("hold",Gold),-8,0)+Group(Food(1),34,27,.45),
        7 => Group(Person("stand",Green),0,-5)+P("M23,48 L11,57 M39,48 L52,57",stroke:Ink,width:5)+P("M8,30 L2,35 M54,30 L61,35",stroke:Gold,width:3),
        8 => Group(Person("up",Purple),0,-6)+P("M13,58 L24,58 M40,58 L51,58",stroke:Gold,width:3),
        9 => Group(Person("hold",Blue),-9,0)+E(39,22,17,17,Gold)+P("M52,16 L58,11 M58,24 L63,24",stroke:Gold,width:3),
        10 => Group(Person("point",Gold),-10,0)+P("M47,10 L47,37 Q60,29 59,18 Z",Green)+E(39,37,11,8,Green)+P("M48,14 L58,10",stroke:Green,width:3),
        _ => Group(Person("hold",Red),-9,0)+R(38,26,20,25,Cream)+P("M42,32 L53,32 M42,39 L53,39",stroke:Blue)
    };
    private static string School(int i) => i switch
    {
        0 => P("M10,46 L44,12 L54,22 L20,56 L6,60 Z",Gold)+P("M10,46 L20,56 L6,60 Z",Cream)+P("M40,16 L50,26",stroke:Red,width:5),
        1 => P("M14,46 L45,15 L55,25 L24,56 Z",Red)+P("M14,46 L24,56 L8,60 Z",Cream)+P("M28,32 L38,42 M34,26 L44,36",stroke:Cream,width:3),
        2 => R(14,6,40,53,Blue)+P("M23,6 L23,59 M8,16 L19,16 M8,28 L19,28 M8,40 L19,40 M8,52 L19,52",stroke:Ink,width:3)+R(30,18,18,21,Cream),
        3 => P("M13,7 L42,7 L53,18 L53,59 L13,59 Z",Cream)+P("M42,7 L42,18 L53,18 M20,28 L45,28 M20,38 L45,38 M20,48 L38,48",stroke:Blue),
        4 => P("M5,37 L47,7 L60,26 L18,56 Z",Gold)+P("M16,31 L21,39 M26,24 L31,32 M36,17 L41,25 M45,11 L50,19",stroke:Ink),
        5 => E(4,39,21,19,Blue)+E(39,39,21,19,Blue)+P("M18,43 L47,5 M46,43 L17,5",stroke:Ink,width:4)+E(28,29,8,8,Gold),
        6 => R(19,20,28,38,Cream)+R(23,10,20,11,Blue)+P("M27,10 L27,3 L38,3 L38,10 Z",Gold)+R(23,32,20,13,Gold),
        7 => P("M9,20 L34,5 L56,20 L32,35 Z",Gold)+P("M9,20 L9,47 L32,60 L32,35 Z",Blue)+P("M32,35 L56,20 L56,47 L32,60 Z",Red),
        8 => R(7,7,50,35,Blue)+R(13,13,38,22,Cream)+P("M32,42 L32,54 M19,56 L45,56",stroke:Ink,width:4),
        9 => R(17,4,31,56,Purple)+R(21,11,23,36,Blue)+E(29,50,7,6,Cream),
        10 => E(7,6,50,50,Cream)+P("M32,13 L32,32 L46,39",stroke:Ink,width:3)+P("M32,8 L32,12 M9,31 L14,31 M51,31 L55,31 M32,51 L32,55",stroke:Gold,width:3),
        _ => R(7,10,50,48,Cream)+R(7,10,50,13,Red)+P("M19,5 L19,16 M45,5 L45,16 M14,31 L20,31 M29,31 L35,31 M44,31 L50,31 M14,42 L20,42 M29,42 L35,42 M44,42 L50,42",stroke:Ink,width:3)
    };
    public static IReadOnlyList<GenericSymbol> All()
    {
        var groups = new (string Category, string[] Labels, Func<int,string> Draw)[]
        {
            ("Feelings", ["Happy","Sad","Angry","Surprised","Calm","Sleepy","Worried","Excited","Scared","Silly","Relaxed","Frustrated"],Face),
            ("Fruit", ["Apple","Banana","Orange","Grapes","Strawberry","Watermelon","Pear","Pineapple","Cherries","Kiwi","Lemon","Avocado"],Fruit),
            ("Food", ["Bread","Sandwich","Pizza","Rice","Soup","Egg","Cheese","Taco","Cookie","Ice cream","Cake","Pancakes"],Food),
            ("Drinks", ["Water","Milk","Juice box","Water bottle","Smoothie","Tea","Hot chocolate","Lemonade","Ice water","Baby bottle","Sippy cup","Fruit drink"],Drinks),
            ("Clothing", ["Shirt","Pants","Dress","Shoe","Sock","Hat","Coat","Backpack","Scarf","Glasses","Glove","Boot"],Clothes),
            ("Animals", ["Dog","Cat","Rabbit","Bear","Fish","Bird","Butterfly","Turtle","Elephant","Lion","Frog","Cow"],Animal),
            ("Play", ["Ball","Blocks","Puzzle","Teddy bear","Doll","Bubbles","Kite","Drum","Swing","Slide","Book","Game controller"],Play),
            ("Places", ["Home","School","Hospital","Playhouse","Park","Beach","Pool","Library","Movie theater","Community center","Camping","Museum"],Place),
            ("Transport", ["Car","Bus","Train","Bicycle","Airplane","Boat","Rocket","Helicopter","Scooter","Wheelchair","Hot air balloon","Skateboard"],Transport),
            ("Weather", ["Sun","Cloud","Rain","Snow","Storm","Wind","Rainbow","Moon","Star","Water drop","Hot","Cold"],Weather),
            ("Body", ["Head","Eye","Ear","Nose","Mouth","Tooth","Hand","Foot","Arm","Leg","Tummy","Heart"],Body),
            ("Daily care", ["Soap","Bath","Shower","Toilet","Toothbrush","Hairbrush","Towel","First aid","Bandage","Medicine","Pajamas","Bed"],Care),
            ("Actions", ["Stretch","Wave","Point","Hug","Read","Drink","Eat","Walk","Jump","Throw","Sing","Draw"],ActionPicture),
            ("Everyday objects", ["Pencil","Crayon","Notebook","Paper","Ruler","Scissors","Glue","Box","Computer","Phone","Clock","Calendar"],School)
        };
        var result = new List<GenericSymbol>();
        foreach (var g in groups) for (var i = 0; i < g.Labels.Length; i++)
        {
            var id = $"generic-{result.Count + 1:000}";
            var xaml = $"<Canvas xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" Width=\"64\" Height=\"64\">{g.Draw(i)}</Canvas>";
            result.Add(new(id, g.Labels[i], g.Category, xaml));
        }
        result.AddRange(Additional(result.Count));
        return result;
    }
    public static BitmapSource Render(GenericSymbol symbol, int size = 256)
    {
        var drawing = (FrameworkElement)XamlReader.Parse(symbol.Xaml);
        var view = new System.Windows.Controls.Viewbox { Child = drawing, Width = size, Height = size };
        view.Measure(new(size,size)); view.Arrange(new Rect(0,0,size,size)); view.UpdateLayout();
        var bitmap = new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32); bitmap.Render(view); bitmap.Freeze(); return bitmap;
    }
}

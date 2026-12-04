namespace PlayLink.Rendering;

/// <summary>Second original PlayLink collection: 200 additional everyday picture choices.</summary>
public static partial class GenericSymbols
{
    private static string Leaves() => P("M32,25 L32,5 M31,18 Q10,1 12,18 Q21,29 32,24 M33,18 Q53,0 52,18 Q43,30 32,24",Green);
    private static string Plate() => E(4,10,56,46,Blue)+E(11,15,42,36,Cream);
    private static string Spoon(double x=0,double y=0,double scale=1) => Group(E(25,3,14,21,Blue)+P("M32,23 L32,58",stroke:Blue,width:5),x,y,scale);
    private static string Fork(double x=0,double y=0,double scale=1) => Group(P("M24,4 L24,22 Q32,31 40,22 L40,4 M32,4 L32,58",stroke:Blue,width:4),x,y,scale);
    private static string Vegetable(int i) => i switch
    {
        0 => P("M18,20 Q30,9 44,21 L22,60 Z",Gold)+P("M28,17 L20,4 M32,17 L35,2 M36,19 L49,7",stroke:Green,width:5)+P("M22,29 L32,32 M23,42 L28,44",stroke:Cream),
        1 => P("M25,35 L39,35 L44,60 L20,60 Z",Green)+E(8,15,24,25,Green)+E(24,3,25,28,Green)+E(36,18,23,24,Green)+P("M31,52 L29,36 M34,46 L42,35",stroke:Cream),
        2 => E(9,18,46,39,Red)+P("M30,20 L16,15 L27,12 L32,4 L36,13 L49,15 L36,21 Z",Green)+P("M17,34 Q17,28 23,27",stroke:Cream,width:3),
        3 => E(20,12,24,47,Gold)+P("M20,19 L44,19 M20,29 L44,29 M20,39 L44,39 M23,49 L41,49 M28,14 L28,55 M36,14 L36,55",stroke:Cream)+P("M20,58 Q2,40 8,20 Q14,27 20,35 Z M44,58 Q61,39 56,21 Q50,29 44,35 Z",Green),
        4 => P("M13,17 Q20,10 26,18 Q32,13 38,18 Q46,10 53,20 L50,49 Q46,61 36,54 Q28,61 20,54 Q11,53 13,17 Z",Red)+P("M30,18 Q28,4 40,5",stroke:Green,width:5)+P("M24,25 L24,47 M41,25 L41,47",stroke:Cream),
        5 => P("M31,13 Q13,24 12,41 C11,64 53,64 53,41 Q51,24 34,13 Z",Cream)+P("M31,14 L26,4 M34,13 L40,4 M31,18 Q18,35 26,54 M35,18 Q48,35 38,54",stroke:Gold),
        6 => P("M17,32 L47,32 L43,58 L22,58 Z",Cream)+P("M5,33 Q10,1 32,4 Q54,1 59,33 Z",Red)+E(15,20,8,7,Cream)+E(33,12,8,8,Cream)+E(46,23,6,6,Cream),
        7 => E(7,16,50,40,"#BD966F")+P("M19,27 L22,29 M39,23 L42,24 M28,44 L31,46 M45,40 L48,42",stroke:"#795A44",width:3),
        8 => P("M5,48 Q25,3 58,13 Q59,43 12,56 Z",Green)+E(16,36,12,12,"#BDD4A0")+E(28,25,12,12,"#BDD4A0")+E(40,17,11,11,"#BDD4A0"),
        _ => P("M31,57 C-5,45 9,3 30,10 C61,-3 72,43 31,57 Z",Green)+P("M31,57 L33,17 M32,39 L17,25 M33,31 L47,18 M31,49 L47,36",stroke:Cream)
    };
    private static string Meal(int i) => i switch
    {
        0 => Plate()+P("M17,22 Q25,12 32,22 Q38,31 45,21 M16,31 Q25,21 32,31 Q38,40 46,31 M18,40 Q28,32 35,42 Q40,46 47,39",stroke:Gold,width:4)+E(29,24,9,9,Red),
        1 => P("M9,26 L55,26 L50,53 L14,53 Z",Blue)+E(9,20,46,15,Cream)+E(18,23,8,6,Gold)+E(30,24,8,6,Gold)+E(42,23,7,6,Gold)+Group(Spoon(),33,0,.55),
        2 => P("M7,28 Q32,4 57,28 L54,36 L10,36 Z",Gold)+P("M11,37 L53,37 L49,43 L15,43 Z",Green)+R(9,44,46,8,"#967253",3)+P("M9,53 L55,53 L51,59 L13,59 Z",Gold)+P("M23,21 L25,21 M37,20 L39,20",stroke:Cream),
        3 => E(5,21,54,29,Gold)+P("M13,27 Q32,12 51,27 L51,42 Q32,55 13,42 Z",Red)+P("M14,33 L21,29 L28,35 L35,29 L42,35 L50,30",stroke:Gold,width:3),
        4 => P("M8,31 L56,31 Q51,58 32,58 Q13,58 8,31 Z",Blue)+E(8,24,48,17,Green)+E(15,22,14,12,Green)+E(29,20,15,12,Green)+E(24,30,10,9,Red)+E(41,26,9,9,Red)+P("M15,35 L21,37 M36,34 L42,35",stroke:Gold,width:3),
        5 => Plate()+P("M15,39 Q18,22 34,19 Q50,19 48,36 Q43,49 25,47 Z","#BC8E62")+P("M39,24 L49,14 M46,14 Q43,7 48,7 Q54,6 53,12 Q59,11 59,17 Q57,23 50,19",Cream)+P("M20,34 Q22,28 28,26",stroke:Gold,width:3),
        6 => Plate()+P("M14,33 Q29,17 44,33 Q29,49 14,33 Z",Red)+P("M43,33 L53,23 L53,43 Z",Red)+E(20,29,3,3,Ink)+P("M35,25 L35,41",stroke:Cream),
        7 => R(7,14,50,43,Green,6)+R(13,20,18,15,Cream,3)+R(35,20,16,15,Gold,3)+R(13,39,38,12,Red,3)+P("M17,14 L17,6 L47,6 L47,14",stroke:Ink,width:4),
        8 => P("M8,38 Q32,4 56,38 L53,53 L10,53 Z",Gold)+P("M13,39 L51,39 L46,49 L18,49 Z",Green)+P("M16,34 Q32,16 48,34",stroke:Cream,width:3),
        _ => Plate()+E(12,20,18,24,Green)+E(29,19,20,24,Gold)+P("M18,24 L22,28 M35,25 L42,32",stroke:Cream,width:3)+P("M44,40 L51,44 M15,45 L24,49",stroke:Red,width:4)
    };
    private static string Snack(int i) => i switch
    {
        0 => R(13,13,38,38,Gold,4)+P("M22,22 L24,22 M38,22 L40,22 M22,38 L24,38 M38,38 L40,38 M30,30 L32,30",stroke:"#967253",width:3),
        1 => P("M12,25 L52,25 L46,59 L18,59 Z",Red)+P("M24,28 L25,55 M39,28 L38,55",stroke:Cream,width:5)+E(13,14,15,16,Cream)+E(28,8,15,17,Cream)+E(39,15,13,14,Cream)+E(22,21,14,13,Cream),
        2 => R(13,12,39,43,Purple)+P("M16,16 L49,16 M16,51 L49,51",stroke:Cream,width:3)+E(25,25,16,17,Red),
        3 => P("M14,17 L50,17 L46,57 L18,57 Z",Cream)+R(10,12,44,7,Blue,2)+E(23,29,18,18,Red)+P("M31,30 L34,24",stroke:Green,width:3),
        4 => E(6,11,52,45,Gold)+E(23,24,18,17,Cream)+P("M10,26 Q15,15 23,19 Q30,9 38,18 Q48,13 54,26",stroke:Red,width:7)+P("M18,22 L21,25 M36,18 L39,22 M44,26 L48,24",stroke:Cream),
        5 => R(15,9,34,42,"#967253")+P("M17,23 L47,23 M17,37 L47,37 M32,10 L32,50",stroke:Ink)+P("M10,41 L32,49 L53,40 L53,58 L10,58 Z",Purple),
        6 => P("M17,17 Q19,4 32,5 Q45,4 47,17 L47,43 Q32,50 17,43 Z",Red)+P("M28,47 L28,59 Q32,64 36,59 L36,47 Z",Gold)+P("M25,14 L25,35",stroke:Cream,width:3),
        7 => P("M19,28 Q-2,1 18,6 Q35,5 34,30 Q37,4 53,9 Q66,19 44,41 Q27,61 13,45 Q4,33 19,28 Z",Gold)+P("M18,29 L43,47 M34,30 L19,46",stroke:Cream,width:3),
        8 => P("M12,23 L53,23 L48,57 L17,57 Z",Blue)+P("M12,22 Q7,10 21,9 Q28,0 37,9 Q55,5 53,23 Z",Gold)+E(22,13,5,5,Red)+E(38,12,5,5,Red)+P("M23,31 L25,50 M39,31 L37,50",stroke:Cream),
        _ => P("M8,34 Q15,11 31,20 Q47,10 57,34 Q43,53 32,45 Q18,53 8,34 Z",Gold)+P("M21,23 L18,44 M32,22 L32,44 M43,23 L47,44",stroke:Cream,width:4)
    };
    private static string Kitchen(int i) => i switch
    {
        0 => Plate(), 1 => P("M7,26 L57,26 Q53,58 32,58 Q11,58 7,26 Z",Blue)+E(7,19,50,17,Cream),
        2 => Spoon(), 3 => Fork(),
        4 => R(13,18,38,33,Green)+P("M13,24 L3,24 L3,37 L13,37 M51,24 L61,24 L61,37 L51,37 M10,17 L54,17 M25,11 L39,11",stroke:Ink,width:3),
        5 => E(9,13,44,31,Blue)+P("M31,43 L31,60",stroke:Ink,width:7)+E(15,18,32,21,Cream),
        6 => P("M15,17 L47,17 L51,49 Q34,60 14,49 Z",Blue)+P("M48,23 L60,16 L56,36 L49,38",Blue)+P("M16,19 Q-2,20 7,43 L16,43",stroke:Gold,width:5)+R(20,10,24,7,Gold)+E(28,3,9,8,Gold),
        7 => R(13,3,38,58,Cream)+P("M14,25 L50,25 M43,11 L43,20 M43,34 L43,47",stroke:Blue,width:4),
        8 => R(8,8,48,51,Blue)+R(15,24,34,27,Ink)+R(19,28,26,18,Cream)+E(15,14,6,6,Gold)+E(28,14,6,6,Gold)+E(41,14,6,6,Gold),
        _ => P("M10,23 L54,23 L51,50 L13,50 Z",Blue)+E(15,28,34,14,Cream)+P("M29,24 L29,10 Q39,2 45,12 M23,17 L35,17",stroke:Ink,width:4)
    };
    private static string Room(int i) => i switch
    {
        0 => Care(11)+Group(Weather(7),38,-2,.4),
        1 => R(9,26,46,29,Green)+R(4,33,12,23,Green)+R(48,33,12,23,Green)+P("M16,43 L48,43 M32,27 L32,43 M11,55 L11,61 M53,55 L53,61",stroke:Ink)+R(18,29,10,11,Gold),
        2 => Group(Kitchen(8),0,6,.7)+Group(Kitchen(7),33,0,.5)+P("M3,60 L60,60",stroke:Ink,width:3),
        3 => Group(Care(1),-1,14,.8)+Group(Care(2),17,-2,.65),
        4 => R(11,25,42,8,Gold)+P("M15,33 L15,59 M49,33 L49,59 M4,20 L4,48 L12,48 M60,20 L60,48 L52,48",stroke:Ink,width:4)+E(22,16,20,8,Cream),
        5 => R(12,8,40,51,Cream)+E(18,28,28,25,Blue)+E(24,33,16,15,Cream)+E(19,15,5,5,Gold)+R(31,14,13,7,Blue,2),
        6 => P("M6,23 L32,4 L58,23 L58,60 L6,60 Z",Blue)+R(12,26,40,32,Cream)+P("M13,35 L51,35 M13,44 L51,44 M13,52 L51,52",stroke:Ink),
        7 => R(8,24,48,7,Gold)+P("M13,31 L13,58 M51,31 L51,58",stroke:Ink,width:4)+Group(School(8),13,-3,.6),
        8 => P("M8,57 L8,7 L48,7 L48,57 M13,57 L13,13 L42,17 L42,57 Z",Blue)+E(34,33,5,5,Gold)+P("M48,57 L59,57",stroke:Ink,width:3),
        _ => R(8,10,48,43,Blue)+P("M32,10 L32,53 M8,32 L56,32",stroke:Cream,width:4)+P("M5,57 L59,57",stroke:Gold,width:4)
    };
    private static string Household(int i) => i switch
    {
        0 => E(17,6,30,19,Cream)+P("M24,24 L40,24 L44,54 L20,54 Z",Blue)+P("M15,58 L49,58",stroke:Ink,width:3),
        1 => R(9,12,46,39,Blue)+P("M16,8 L16,12 M48,8 L48,12 M24,51 L20,59 M40,51 L44,59",stroke:Ink,width:3)+R(15,18,33,26,Cream),
        2 => R(6,19,52,28,Purple,11)+P("M13,25 Q32,34 52,25 M12,40 Q32,32 53,40",stroke:Cream),
        3 => P("M8,12 L51,12 L57,57 L14,57 Z",Blue)+P("M19,13 L25,56 M32,13 L38,56 M45,13 L51,56",stroke:Cream,width:4),
        4 => E(7,6,49,49,Cream)+E(13,12,37,37,Blue)+P("M20,23 L34,17 M19,30 L26,27",stroke:Cream,width:3)+P("M32,55 L32,62",stroke:Gold,width:5),
        5 => P("M13,19 L51,19 L47,58 L17,58 Z",Green)+R(10,12,44,7,Blue,2)+P("M25,12 L25,6 L39,6 L39,12 M24,28 L26,49 M39,28 L37,49",stroke:Ink,width:3),
        6 => P("M36,5 L23,38",stroke:Gold,width:5)+P("M12,35 L34,43 L29,60 L5,51 Z",Green)+P("M11,42 L8,51 M19,44 L16,54 M26,47 L23,57",stroke:Cream),
        7 => R(10,35,40,20,Red,8)+E(13,50,10,10,Ink)+E(40,50,10,10,Ink)+P("M35,36 L39,15 Q49,2 54,15 L54,31",stroke:Blue,width:5),
        8 => E(6,7,23,23,Gold)+E(13,14,9,9,Cream)+P("M25,25 L55,55 M43,43 L50,36 M49,49 L56,42",stroke:Gold,width:7),
        _ => R(13,8,38,50,Cream)+R(19,15,26,19,Blue)+E(20,42,7,7,Green)+E(38,42,7,7,Red)+P("M19,4 L19,8 M45,4 L45,8",stroke:Ink,width:3)
    };
    private static string Community(int i) => i switch
    {
        0 => R(8,24,48,34,Cream)+P("M5,24 L13,8 L51,8 L59,24 Z",Red)+P("M16,10 L14,25 M30,10 L30,25 M44,10 L46,25",stroke:Cream,width:7)+R(26,35,14,23,Blue),
        1 => R(6,13,52,43,Blue)+R(12,21,40,28,Cream)+P("M13,22 L32,36 L51,22 M13,48 L26,35 M51,48 L38,35",stroke:Red),
        2 => P("M7,59 L7,19 L57,19 L57,59 Z",Red)+R(14,30,36,29,Cream)+P("M20,16 L20,5 L44,5 L44,16 Z",Gold)+P("M22,36 L42,36 M22,45 L42,45",stroke:Blue,width:3),
        3 => R(7,21,50,38,Blue)+P("M3,21 L32,3 L61,21 Z",Gold)+P("M32,30 L37,37 L46,38 L40,44 L42,54 L32,49 L22,54 L24,44 L18,38 L27,37 Z",Cream),
        4 => R(9,12,46,47,Cream)+P("M32,20 L32,39 M22,30 L42,30",stroke:Green,width:6)+R(24,45,16,14,Blue),
        5 => P("M5,59 L5,22 L32,6 L59,22 L59,59 Z",Gold)+P("M13,24 L13,49 M26,24 L26,49 M39,24 L39,49 M51,24 L51,49 M9,54 L55,54",stroke:Cream,width:6),
        6 => Group(Place(4),-5,-2,.7)+P("M13,45 L56,45 M17,50 L52,50 M21,50 L21,60 M47,50 L47,60 M17,40 L52,40",stroke:Gold,width:4),
        7 => Group(Animal(9),0,-6,.75)+P("M8,8 L8,58 M25,8 L25,58 M42,8 L42,58 M59,8 L59,58 M6,57 L61,57",stroke:Blue,width:3),
        8 => R(7,18,50,37,Blue)+P("M7,18 L13,7 L51,7 L57,18 Z",Green)+E(17,28,12,13,Gold)+E(37,28,12,13,Red)+P("M13,59 L51,59",stroke:Ink,width:4),
        _ => R(8,10,48,49,Cream)+P("M10,22 L54,22",stroke:Blue,width:4)+Group(Transport(4),20,17,.4)+P("M17,15 L24,15 M33,15 L45,15",stroke:Gold,width:3)
    };
    private static string People(int i)
    {
        var tones=new[]{"#A96F4D","#E4B48B","#8B5A42","#C38A62","#D9A078"};
        string Human(string pose,string shirt) => Person(pose,shirt).Replace(Skin,tones[i%tones.Length],StringComparison.Ordinal);
        return i switch
        {
            0 => Group(Human("stand",Green),-7,1,.85)+Group(Person("wave",Gold).Replace(Skin,"#C38A62",StringComparison.Ordinal),31,25,.5),
            1 => Group(Human("stand",Purple),-7,1,.85)+Group(Person("hold",Blue).Replace(Skin,"#8B5A42",StringComparison.Ordinal),31,26,.5),
            2 => Human("hold",Blue)+P("M22,32 L22,42 Q32,52 42,42 L42,32 M32,47 L32,54",stroke:Cream,width:3)+E(29,51,6,6,Gold),
            3 => Human("point",Green)+Group(Play(10),30,30,.5),
            4 => Human("stand",Gold)+P("M17,14 Q15,-1 32,2 Q49,-1 47,14 L53,17 L11,17 Z",Red)+R(28,4,8,10,Gold,1),
            5 => Human("wave",Blue)+P("M18,9 L22,1 L42,1 L46,9 L43,14 L20,14 Z",Blue)+P("M32,32 L35,37 L32,42 L29,37 Z",Gold),
            6 => Human("hold",Cream)+P("M17,16 L17,10 Q11,2 23,5 Q31,0 39,5 Q53,2 48,11 L47,16 Z",Cream)+P("M29,35 L29,46 M35,35 L35,46",stroke:Gold),
            7 => Human("stand",Gold)+P("M18,13 Q18,-2 32,2 Q46,-2 46,13 L51,16 L13,16 Z",Gold)+P("M25,33 L39,46 M39,33 L25,46",stroke:Cream,width:3),
            8 => Group(Human("wave",Purple),-5,15,.72)+Group(Person("wave",Green).Replace(Skin,"#E4B48B",StringComparison.Ordinal),26,15,.72),
            _ => Group(Human("stand",Blue),-3,1,.9)+P("M48,33 L48,59",stroke:Gold,width:4)+P("M25,10 Q32,5 39,10",stroke:"#B9BDC4",width:5)
        };
    }
    private static string Learning(int i) => i switch
    {
        0 => Group(Play(10),0,7,.9)+P("M37,2 L59,2 L59,15 L49,15 L42,21 L42,15 L37,15 Z",Gold),
        1 => Group(School(3),-5,0,.9)+Group(School(0),26,17,.65),
        2 => R(4,4,56,54,Cream)+Group(Fruit(0),-2,14,.55)+Group(School(1),33,9,.5),
        3 => R(7,6,44,40,Cream,1)+P("M12,38 L23,24 L33,34 L40,26 L46,38 Z",Green)+E(33,13,8,8,Gold)+P("M16,47 L11,61 M42,47 L48,61",stroke:Ink,width:3)+P("M59,17 L49,37",stroke:Gold,width:4)+P("M48,35 L54,39 L48,48 L42,49 Z",Blue),
        4 => R(7,12,50,43,Cream)+E(13,19,9,9,Red)+E(28,19,9,9,Gold)+E(43,19,9,9,Green)+E(13,37,9,9,Blue)+E(28,37,9,9,Purple),
        5 => R(7,11,22,43,Gold)+R(35,11,22,43,Blue)+P("M13,20 L23,20 M41,20 L51,20 M13,30 L23,30 M41,30 L51,30",stroke:Cream,width:3),
        6 => E(8,9,48,46,Blue)+P("M12,23 L23,12 L32,20 L28,31 L17,35 L16,44 M45,18 L38,27 L43,38 L37,48 L44,53",Green)+P("M32,7 L32,57 M8,32 L56,32",stroke:Cream,width:1.5),
        7 => P("M24,5 L40,5 M27,6 L27,24 L9,50 Q6,58 15,59 L49,59 Q58,58 55,50 L37,24 L37,6",Cream)+P("M19,39 L45,39 L52,53 L12,53 Z",Green)+E(28,30,5,5,Blue)+E(32,44,6,6,Gold),
        8 => Group(Person("hold",Gold),-3,4,.9)+P("M14,20 Q32,5 50,20",stroke:Blue,width:5)+R(11,18,8,15,Blue)+R(46,18,8,15,Blue),
        _ => R(6,12,52,42,Green)+P("M14,25 L22,25 M14,39 L22,39 M29,25 L49,25 M29,39 L49,39",stroke:Cream,width:4)+P("M12,25 L15,29 L22,20 M12,39 L15,43 L22,34",stroke:Gold,width:3)
    };
    private static string Sport(int i) => i switch
    {
        0 => E(6,6,52,52,Cream)+P("M26,23 L39,23 L43,35 L32,43 L21,35 Z",Ink)+P("M26,23 L20,10 M39,23 L47,12 M43,35 L57,36 M32,43 L31,58 M21,35 L7,37",stroke:Ink,width:3),
        1 => E(6,6,52,52,Gold)+P("M6,32 L58,32 M32,6 L32,58 M14,13 Q39,32 14,51 M50,13 Q25,32 50,51",stroke:Ink,width:2.5),
        2 => E(21,5,31,36,Green)+P("M26,12 L46,34 M45,11 L25,34 M30,40 L11,59",stroke:Ink,width:4)+E(5,8,14,14,Gold),
        3 => P("M7,42 Q16,35 25,42 Q34,49 43,42 Q52,35 60,42 M7,54 Q16,47 25,54 Q34,61 43,54 Q52,47 60,54",stroke:Blue,width:4)+E(16,17,14,14,Skin)+P("M27,30 L42,17 L54,25 M29,31 L45,36",stroke:Skin,width:6),
        4 => E(6,7,52,50,Cream)+P("M16,13 Q36,32 16,51 M48,13 Q28,32 48,51 M20,21 L15,24 M23,29 L18,32 M23,37 L18,40 M44,21 L49,24 M41,29 L46,32 M41,37 L46,40",stroke:Red,width:2.5),
        5 => P("M7,35 Q19,6 49,14 Q63,32 47,49 Q19,61 7,35 Z","#B58B64")+P("M19,44 L45,23 M25,33 L30,39 M31,28 L36,34 M37,23 L42,29",stroke:Cream,width:3),
        6 => R(8,20,14,32,Blue)+R(43,20,14,32,Blue)+P("M22,36 L43,36 M4,26 L4,46 M61,26 L61,46",stroke:Ink,width:5),
        7 => P("M8,35 L19,35 L26,43 L47,43 Q59,43 56,54 L9,54 Z",Purple)+E(13,53,9,9,Gold)+E(39,53,9,9,Gold)+P("M14,35 L14,21 L28,21 L28,40",Blue),
        8 => R(8,9,48,45,Green)+P("M11,32 L53,32 M32,11 L32,52",stroke:Cream,width:2)+E(17,23,11,11,Red)+P("M26,32 L36,45",stroke:Gold,width:4)+E(43,18,6,6,Cream),
        _ => E(7,36,18,18,Blue)+E(26,8,12,13,Skin)+P("M32,22 L24,36 L38,39 L48,56 M24,36 L15,28 M31,26 L46,23",stroke:Green,width:6)+P("M7,58 L57,58",stroke:Gold,width:3)
    };
    private static string Outdoor(int i) => i switch
    {
        0 => P("M32,57 L32,27",stroke:Green,width:4)+E(21,2,21,22,Red)+E(5,17,23,22,Red)+E(35,17,23,22,Red)+E(21,30,22,22,Red)+E(23,20,18,18,Gold)+P("M31,48 Q8,37 16,54 Q26,59 32,53",Green),
        1 => P("M32,59 L32,42",stroke:"#B58B64",width:7)+P("M32,3 L13,24 L22,24 L7,43 L57,43 L42,24 L51,24 Z",Green),
        2 => P("M5,58 L25,12 L40,40 L48,26 L61,58 Z",Blue)+P("M18,29 L25,12 L33,28 L26,24 Z",Cream),
        3 => P("M4,44 Q16,38 29,44 Q45,51 60,44 M4,54 Q17,48 30,54 Q46,61 60,54",stroke:Blue,width:4)+P("M8,36 L26,12 L42,36 Z",Green)+P("M35,37 L49,18 L62,37 Z",Gold),
        4 => P("M32,59 L32,24",stroke:Green,width:5)+P("M32,32 Q5,31 11,9 Q31,10 32,32 M32,46 Q58,44 55,22 Q35,23 32,46",Green),
        5 => P("M17,32 L47,32 L43,59 L21,59 Z",Gold)+P("M32,32 L32,6 M32,22 Q13,18 15,5 Q29,5 32,17 M32,29 Q51,26 51,11 Q36,12 32,24",Green),
        6 => R(9,23,34,31,Green,5)+P("M43,31 L58,19 L61,23 L47,44",Green)+P("M9,28 Q-1,24 2,44 L10,46 M19,23 L19,12 Q28,6 35,13 L35,23",stroke:Ink,width:3),
        7 => P("M27,5 L37,5 L37,35 L49,35 Q47,59 32,61 Q17,59 15,35 L27,35 Z",Blue)+P("M32,6 L32,43",stroke:Gold,width:5),
        8 => P("M14,56 L48,56 M32,54 L32,20",stroke:Ink,width:3)+P("M32,32 L6,17 L22,4 Z",Red)+P("M32,32 L47,6 L61,22 Z",Gold)+P("M32,32 L58,47 L42,61 Z",Green)+P("M32,32 L17,58 L3,42 Z",Blue)+E(27,27,10,10,Cream),
        _ => P("M14,57 L50,57 M19,51 L45,51",stroke:"#B58B64",width:6)+P("M16,45 Q8,31 28,13 L29,28 Q40,12 35,3 Q61,28 49,45 Q34,59 16,45 Z",Red)+P("M25,46 Q21,36 32,27 Q45,38 39,47 Z",Gold)
    };
    private static string Sea(int i) => i switch
    {
        0 => P("M5,27 Q20,12 38,28 Q53,30 59,17 L59,42 Q49,39 44,41 Q34,61 15,47 Q5,41 5,27 Z",Blue)+E(12,30,4,4,Ink)+P("M20,18 L20,8 M20,11 L13,6 M20,11 L27,6",stroke:Blue,width:3),
        1 => P("M5,32 Q21,8 41,23 L53,17 L52,27 L61,31 L50,35 Q37,59 19,48 L31,38 L17,34 Z",Blue)+E(40,27,4,4,Ink),
        2 => E(16,15,32,36,Purple)+P("M20,43 Q1,37 7,55 M27,47 Q16,63 11,55 M36,47 Q46,63 51,55 M43,43 Q62,37 57,55",stroke:Purple,width:6)+E(24,26,4,5,Ink)+E(37,26,4,5,Ink)+P("M27,37 Q32,41 37,37"),
        3 => P("M7,33 Q9,4 32,4 Q55,4 57,33 Q49,41 41,34 Q32,42 23,34 Q15,41 7,33 Z",Purple)+P("M17,37 Q10,49 17,60 M31,39 Q24,50 31,61 M46,37 Q39,49 46,60",stroke:Purple,width:4),
        4 => E(14,25,37,25,Red)+P("M18,29 L5,17 L8,9 M46,29 L59,17 L56,9 M17,40 L5,46 M22,47 L14,57 M46,40 L59,46 M41,47 L49,57",stroke:Red,width:4)+E(21,17,8,10,Cream)+E(37,17,8,10,Cream)+E(24,20,3,4,Ink)+E(40,20,3,4,Ink),
        5 => P("M32,5 L39,23 L59,24 L43,37 L48,58 L32,46 L15,58 L20,37 L4,24 L25,23 Z",Red)+E(26,26,4,4,Ink)+E(36,26,4,4,Ink)+P("M28,36 Q32,40 36,36",width:2),
        6 => P("M12,52 Q0,27 15,13 Q32,-3 49,13 Q64,27 52,52 L37,57 L27,57 Z",Cream)+P("M31,53 L16,14 M32,53 L32,7 M33,53 L49,14 M29,53 L7,29 M35,53 L58,29",stroke:Gold,width:3),
        7 => P("M18,20 Q23,2 40,9 L48,20 L38,25 Q28,28 37,38 Q48,50 35,58 Q19,65 17,51 Q17,40 28,43 Q20,45 26,51 Q34,56 34,48 L22,34 Z",Gold)+E(29,15,4,4,Ink)+P("M23,30 L12,36 L24,40 Z",Red),
        8 => P("M5,36 Q18,15 39,24 L43,8 L50,26 L60,20 L57,36 L63,48 L49,44 Q24,59 5,36 Z",Blue)+E(16,31,4,4,Ink)+P("M8,38 L24,41 L20,45 L17,41 L14,44 L11,40",Cream),
        _ => P("M11,56 L52,56 M22,54 L22,31 L10,20 M22,40 L36,29 L36,9 M36,23 L49,16 M36,35 L50,42 L56,31",stroke:Red,width:7)
    };
    private static string MoreAnimal(int i) => i switch
    {
        0 => E(8,16,47,38,Cream)+P("M14,18 L5,7 L23,13 M43,18 L57,7 L47,28",Cream)+E(18,32,29,20,Skin)+E(24,37,4,4,Ink)+E(38,37,4,4,Ink)+E(20,26,4,4,Ink)+E(41,26,4,4,Ink),
        1 => E(8,7,18,19,Gold)+E(39,7,18,19,Gold)+E(12,17,42,40,Gold)+P("M13,28 L22,31 M51,28 L42,31 M16,43 L22,42 M48,43 L42,42 M28,18 L30,25 M36,18 L34,25",stroke:Ink,width:3)+E(24,30,4,4,Ink)+E(37,30,4,4,Ink)+P("M28,40 L36,40 L32,45 Z",Ink),
        2 => P("M15,22 L24,5 L40,5 L49,22 L43,55 L22,55 Z","#BD936E")+P("M19,23 L14,3 L29,13 M38,13 L50,3 L46,24", "#BD936E")+P("M25,10 L19,30 L20,43",stroke:Ink,width:6)+E(26,25,4,4,Ink)+E(39,25,4,4,Ink)+E(24,41,19,12,Skin),
        3 => E(9,19,46,35,Cream)+E(4,12,17,19,Ink)+E(44,12,17,19,Ink)+E(20,25,25,31,"#B5AD9A")+E(24,32,4,4,Ink)+E(37,32,4,4,Ink)+P("M28,42 L35,42 L32,47 Z",Ink),
        4 => P("M22,57 L22,31 L16,17 L27,11 L43,17 L42,57 Z",Gold)+P("M24,12 L22,4 M38,14 L40,5",stroke:Gold,width:4)+E(28,23,5,5,"#97734F")+E(34,38,6,7,"#97734F")+E(25,49,5,5,"#97734F")+E(35,20,3,3,Ink),
        5 => E(5,19,21,25,"#B9BDC4")+E(39,19,21,25,"#B9BDC4")+E(15,14,35,43,"#B9BDC4")+E(23,28,4,5,Ink)+E(38,28,4,5,Ink)+E(27,34,11,15,Ink),
        6 => E(9,15,47,42,Gold)+P("M12,22 L14,4 L28,17 M38,17 L52,4 L53,25",Gold)+P("M13,34 Q21,30 32,47 Q43,30 53,34 Q47,57 32,57 Q17,57 13,34 Z",Cream)+E(23,28,4,4,Ink)+E(40,28,4,4,Ink)+E(28,43,9,6,Ink),
        7 => E(17,7,30,50,Ink)+E(22,25,20,28,Cream)+E(24,18,4,4,Cream)+E(37,18,4,4,Cream)+P("M28,24 L37,24 L32,30 Z",Gold)+P("M15,26 L7,43 M49,26 L57,43",stroke:Ink,width:7)+P("M23,57 L15,61 M41,57 L49,61",stroke:Gold,width:4),
        8 => E(8,11,48,46,Purple)+E(14,18,18,20,Cream)+E(32,18,18,20,Cream)+E(20,23,7,9,Ink)+E(37,23,7,9,Ink)+P("M27,39 L37,39 L32,46 Z",Gold)+P("M13,15 L10,4 L27,12 M39,12 L55,4 L51,17",Purple),
        _ => P("M16,52 Q2,25 28,15 Q43,8 50,21 Q61,41 47,48 Q37,52 37,39 Q38,31 44,34 Q47,39 43,41",stroke:Green,width:10)+P("M15,51 L25,56 L36,56",stroke:Green,width:10)+E(27,15,4,4,Ink)+P("M22,21 L13,21 M14,21 L11,17 M14,21 L11,25",stroke:Red)
    };
    private static string Creature(int i) => i switch
    {
        0 => E(13,15,38,42,Red)+E(22,6,20,17,Ink)+P("M32,21 L32,56 M14,28 L5,24 M14,41 L5,45 M50,28 L59,24 M50,41 L59,45",stroke:Ink,width:3)+E(20,27,7,7,Ink)+E(38,27,7,7,Ink)+E(20,42,7,7,Ink)+E(38,42,7,7,Ink),
        1 => E(7,5,24,27,Cream)+E(33,5,24,27,Cream)+E(12,23,42,30,Gold)+P("M24,25 L24,51 M38,25 L38,51",stroke:Ink,width:5)+E(45,31,4,4,Ink)+P("M12,38 L5,38",stroke:Ink,width:3),
        2 => E(22,5,20,15,"#B58B64")+E(21,25,22,15,"#B58B64")+E(17,43,30,18,"#B58B64")+P("M24,30 L9,20 M40,30 L55,20 M24,35 L8,38 M40,35 L56,38 M25,45 L12,58 M39,45 L52,58",stroke:Ink,width:2.5),
        3 => E(20,18,25,32,Purple)+P("M23,25 L7,12 L3,26 M22,32 L5,30 L2,42 M23,40 L9,49 L9,59 M42,25 L57,12 L61,26 M43,32 L59,30 L62,42 M42,40 L55,49 L55,59",stroke:Ink,width:3)+E(26,25,4,4,Cream)+E(36,25,4,4,Cream),
        4 => P("M5,48 Q15,40 32,47 L47,47 L52,33 L59,35 L58,52 Q30,64 5,54 Z",Green)+E(14,17,34,34,Gold)+P("M32,24 Q19,21 20,35 Q24,48 36,41 Q43,35 35,30 Q28,27 28,35",stroke:Ink)+P("M51,35 L49,24 M57,35 L61,25",stroke:Green,width:3),
        5 => string.Concat(new[]{(4,36),(14,32),(25,30),(36,26)}.Select(p=>E(p.Item1,p.Item2,17,20,Green)))+E(42,16,19,24,Gold)+E(51,22,4,4,Ink)+P("M48,17 L45,7 M56,17 L60,8 M13,54 L13,60 M29,50 L29,56 M42,45 L42,51",stroke:Ink),
        6 => P("M6,16 Q25,5 30,29 Q27,50 7,48 Z",Blue)+P("M58,16 Q39,5 34,29 Q37,50 57,48 Z",Blue)+P("M32,10 L32,57 M31,13 L24,5 M33,13 L40,5",stroke:Ink,width:4)+P("M14,22 L27,31 M50,22 L37,31",stroke:Cream,width:3),
        7 => E(12,27,40,18,Green)+P("M42,30 L51,16 M48,17 L59,11 M22,41 L10,58 L33,58 M38,41 L50,55 M17,28 L8,19",stroke:Green,width:4)+E(44,27,4,4,Ink),
        8 => E(13,20,39,33,Blue)+E(22,8,21,19,Green)+P("M32,24 L32,52 M15,30 L4,25 M15,42 L5,49 M50,30 L60,25 M50,42 L60,49 M26,10 L21,3 M39,10 L44,3",stroke:Ink,width:2.5),
        _ => P("M9,46 Q8,22 20,22 Q32,22 31,43 Q31,56 42,53 Q55,51 55,33",stroke:Red,width:11)+E(13,24,3,4,Ink)+E(21,24,3,4,Ink)+P("M16,33 Q20,36 24,32",width:1.5)
    };
    private static string Comfort(int i) => i switch
    {
        0 => Group(Person("hug",Blue).Replace("M28,23 Q32,26 36,23","M28,25 Q32,20 36,25",StringComparison.Ordinal),0,0,.95)+P("M32,36 L29,41 L35,43 L30,49",stroke:Red,width:3),
        1 => Group(Body(0).Replace("M25,43 Q32,48 40,43","M25,46 Q32,37 40,46",StringComparison.Ordinal),0,0,.9)+P("M42,5 L38,14 L46,17 L40,25",stroke:Red,width:4),
        2 => R(13,13,38,40,Blue)+R(22,6,20,8,Gold)+P("M32,24 L32,44 M23,29 L41,39 M23,39 L41,29",stroke:Cream,width:3),
        3 => R(14,16,36,41,Red,10)+R(22,7,20,10,Gold)+E(23,29,18,17,Cream),
        4 => Group(Body(0),0,0,.9)+P("M12,30 Q10,6 31,4 Q52,6 50,30",stroke:Blue,width:5)+R(9,26,9,17,Blue)+R(44,26,9,17,Blue),
        5 => Group(Person("hug",Purple).Replace("M28,23 Q32,26 36,23","M28,25 Q32,20 36,25",StringComparison.Ordinal),0,0,.9)+P("M40,9 L40,25 M50,5 L50,29 M60,10 L60,24",stroke:Gold,width:3)+P("M39,31 L61,4",stroke:Red,width:3),
        6 => E(13,5,38,38,Skin)+P("M22,21 Q26,18 29,21 M35,21 Q39,18 42,21 M26,30 Q32,35 38,30",width:2)+P("M6,53 Q17,43 28,53 Q41,63 56,53 M50,48 L56,53 L50,58",stroke:Blue,width:3),
        7 => P("M7,16 L57,16 L52,57 L12,57 Z",Cream)+P("M15,17 L20,7 L30,12 L37,3 L49,17 Z",Blue)+P("M25,34 L39,34",stroke:Gold,width:4),
        8 => Group(Person("stand",Green),8,6,.8)+E(5,3,54,58,"Transparent",Blue,2)+P("M3,31 L12,31 M7,27 L3,31 L7,35 M52,31 L61,31 M57,27 L61,31 L57,35",stroke:Blue,width:2),
        _ => Group(Person("hold",Gold),-7,0,.88)+E(39,30,19,24,Blue)+P("M48,31 L48,53 M42,43 L55,43",stroke:Cream,width:2)
    };
    private static string MoreAction(int i) => i switch
    {
        0 => P("M8,40 L19,40 L25,51 L39,51 L45,40 L57,40 L57,55 L7,55 Z",Blue)+P("M32,5 L32,34 M21,24 L32,35 L43,24",stroke:Green,width:5),
        1 => P("M8,40 L19,40 L25,51 L39,51 L45,40 L57,40 L57,55 L7,55 Z",Blue)+P("M32,34 L32,5 M21,16 L32,5 L43,16",stroke:Gold,width:5),
        2 => P("M14,16 L50,16 L50,55 L14,55 Z",Blue)+P("M14,16 L39,7 L39,49 L14,55 Z",Cream)+E(31,31,4,4,Gold),
        3 => R(14,7,37,50,Blue)+R(20,14,24,36,Cream)+E(37,31,4,4,Gold)+P("M4,32 L14,32 M9,27 L14,32 L9,37",stroke:Red,width:3),
        4 => Group(Person("hold",Green),-7,4,.85)+P("M38,39 L57,39 L57,58 L38,58 Z",Gold)+P("M37,33 L57,33 M49,27 L57,33 L49,38",stroke:Blue,width:3),
        5 => Group(Person("hold",Gold),-7,4,.85)+P("M38,39 L57,39 L57,58 L38,58 Z",Blue)+P("M57,32 L38,32 M45,27 L38,32 L45,37",stroke:Green,width:3),
        6 => Group(Person("wave",Purple),-9,3,.8)+P("M38,16 L57,16 L57,52 L38,52 Z",Blue)+P("M42,33 L54,33 M48,27 L54,33 L48,39",stroke:Cream,width:3),
        7 => Group(Person("point",Blue),-9,3,.8)+P("M38,16 L57,16 L57,52 L38,52 Z",Green)+P("M54,33 L42,33 M48,27 L42,33 L48,39",stroke:Cream,width:3),
        8 => E(12,5,40,42,Skin)+P("M22,24 Q26,20 30,24 M35,24 Q39,20 43,24 M28,34 L37,34",stroke:Ink)+P("M18,49 Q32,42 47,49 M13,56 Q32,47 52,56",stroke:Blue,width:3),
        _ => Group(Person("up",Green),-5,5,.85)+P("M8,4 L8,14 M3,9 L13,9 M53,8 L53,18 M48,13 L58,13",stroke:Gold,width:3)
    };
    private static string Accessory(int i) => i switch
    {
        0 => P("M9,25 Q32,-3 55,25 L55,35 L47,35 L44,27 L20,27 L17,35 L9,35 Z",Blue)+P("M17,34 L22,52 L41,52 L47,34",stroke:Ink,width:3),
        1 => P("M32,5 L32,51 Q32,64 22,58",stroke:Ink,width:3)+P("M4,30 Q32,-4 60,30 Q50,24 43,30 Q32,24 21,30 Q12,24 4,30 Z",Purple)+P("M32,7 L21,29 M32,7 L43,29",stroke:Cream),
        2 => R(20,3,24,58,Green)+R(12,17,40,31,Blue)+E(19,20,26,25,Cream)+P("M32,24 L32,33 L40,37",stroke:Ink),
        3 => R(5,20,54,25,"#B58B64")+R(22,16,23,33,Gold)+R(27,23,13,19,Cream)+P("M31,33 L43,33",stroke:Ink,width:3),
        4 => P("M20,5 L45,5 L40,19 L48,51 L32,61 L17,51 L25,19 Z",Blue)+P("M24,19 L40,19 M23,31 L43,38 M21,43 L45,50",stroke:Cream,width:3),
        5 => E(13,15,38,38,Gold)+E(21,23,22,22,Cream)+P("M21,16 L27,5 L38,5 L45,16 L33,24 Z",Blue),
        6 => R(10,21,44,36,Purple,8)+P("M20,21 L20,12 Q32,2 44,12 L44,21",stroke:Gold,width:5)+R(27,35,11,7,Gold,2),
        7 => P("M16,20 L48,20 L48,53 L16,53 Z",Gold)+P("M16,20 L24,6 L40,6 L48,20 M20,11 L44,11",stroke:Green,width:4)+P("M22,27 L42,27 M22,37 L42,37",stroke:Cream,width:3),
        8 => P("M11,18 L28,18 L28,54 L11,54 Z M36,18 L53,18 L53,54 L36,54 Z",Red)+P("M19,18 L19,5 M45,18 L45,5",stroke:Ink,width:4)+P("M14,29 L25,29 M39,29 L50,29",stroke:Cream,width:3),
        _ => P("M18,9 L25,9 Q32,22 39,9 L46,9 L54,24 L47,30 L47,57 L17,57 L17,30 L10,24 Z",Gold)+P("M32,22 L32,57",stroke:Ink,width:2)+R(18,32,28,5,Blue,1)+R(18,44,28,5,Blue,1)
    };
    private static string ColorSymbol(int i)
    {
        var colors=new[]{"#E7776E","#79ADD1","#F3C455","#83B79B","#EBA460","#ADA0CD","#E7A6BF","#A98365","#334C4B","#FFFFFF"};
        return P("M20,8 L45,8 L53,19 L53,48 L41,59 L12,59 L12,20 Z",colors[i])+P("M20,8 L20,19 L12,20 M45,8 L45,19 L53,19",stroke:Ink)+P("M20,27 L20,46",stroke:i==9?"#DCE7E2":Cream,width:3);
    }
    private static string Shape(int i) => i switch
    {
        0 => E(8,8,48,48,Red), 1 => R(9,9,46,46,Blue,1), 2 => P("M32,5 L59,57 L5,57 Z",Gold),
        3 => R(4,17,56,32,Green,1), 4 => E(5,16,54,33,Purple), 5 => P("M32,4 L59,32 L32,60 L5,32 Z",Blue),
        6 => P("M32,4 L60,24 L50,57 L14,57 L4,24 Z",Gold), 7 => P("M18,7 L46,7 L60,32 L46,57 L18,57 L4,32 Z",Green),
        8 => P("M19,5 L45,5 L59,19 L59,45 L45,59 L19,59 L5,45 L5,19 Z",Red),
        _ => P("M17,3 L47,3 L47,19 L61,19 L61,45 L47,45 L47,61 L17,61 L17,45 L3,45 L3,19 L17,19 Z",Purple)
    };
    private static string Number(int i)
    {
        var paths=new[]{"M24,15 L32,7 L32,55 M22,55 L42,55","M16,20 Q16,5 32,5 Q50,5 49,20 Q48,29 16,55 L50,55","M16,10 Q44,-1 48,16 Q49,28 31,30 Q52,29 49,44 Q46,63 16,53","M41,56 L41,6 L12,39 L52,39","M49,7 L18,7 L17,29 Q48,17 49,40 Q49,62 17,53","M45,8 Q16,1 15,36 Q12,59 34,57 Q52,55 47,38 Q43,23 17,33","M13,8 L52,8 L26,57","M32,30 C5,28 12,4 32,5 C53,4 59,28 32,30 C5,29 7,59 32,58 C57,59 59,29 32,30","M18,55 Q49,62 49,28 Q51,3 30,5 Q11,5 14,23 Q18,39 47,29","M13,16 L20,9 L20,55 M39,8 C22,8 22,56 39,56 C57,56 57,8 39,8"};
        var n=i+1; var dots="";
        for(var k=0;k<n;k++) dots+=E(5+(k%5)*12,58+(k/5)*3,3,3,Green,"Transparent",0);
        return Group(P(paths[i],stroke:Blue,width:6),3,0,.9)+dots;
    }
    private static IEnumerable<GenericSymbol> Additional(int offset)
    {
        var groups=new (string Category,string[] Labels,Func<int,string> Draw)[]
        {
            ("Vegetables",["Carrot","Broccoli","Tomato","Corn","Bell pepper","Onion","Mushroom","Potato","Peas","Lettuce"],Vegetable),
            ("Meals",["Pasta","Cereal","Burger","Hot dog","Salad","Chicken","Fish meal","Lunch box","Quesadilla","Dinner"],Meal),
            ("Snacks",["Cracker","Popcorn","Snack bar","Yogurt","Donut","Chocolate","Ice pop","Pretzel","Muffin","Croissant"],Snack),
            ("Kitchen",["Plate","Bowl","Spoon","Fork","Cooking pot","Frying pan","Kettle","Refrigerator","Oven","Sink"],Kitchen),
            ("Rooms and home",["Bedroom","Living room","Kitchen room","Bathroom room","Dining room","Laundry room","Garage","Desk","Door","Window"],Room),
            ("Household objects",["Lamp","Television","Pillow","Blanket","Mirror","Trash can","Broom","Vacuum","Key","Remote control"],Household),
            ("Community places",["Shop","Post office","Fire station","Police station","Pharmacy","Bank","Picnic area","Zoo","Aquarium","Airport"],Community),
            ("People",["Parent","Caregiver","Doctor","Teacher","Firefighter","Police officer","Cook","Builder","Friends together","Older adult"],People),
            ("Learning",["Story time","Writing","Art time","Painting","Counting","Matching","Geography","Science","Listening","Checklist"],Learning),
            ("Sports",["Soccer","Basketball","Tennis","Swimming","Baseball","Football","Exercise weights","Roller skating","Table tennis","Running"],Sport),
            ("Outdoors",["Flower","Pine tree","Mountain","River","Leaf","Plant","Watering can","Shovel","Pinwheel","Campfire"],Outdoor),
            ("Sea life",["Whale","Dolphin","Octopus","Jellyfish","Crab","Starfish","Seashell","Seahorse","Shark","Coral"],Sea),
            ("More animals",["Pig","Tiger","Horse","Sheep","Giraffe","Koala","Fox","Penguin","Owl","Snake"],MoreAnimal),
            ("Small creatures",["Ladybug","Bee","Ant","Spider","Snail","Caterpillar","Dragonfly","Grasshopper","Beetle","Worm"],Creature),
            ("Comfort and needs",["Tummy hurts","Head hurts","Cold pack","Warm pack","Ear defenders","Too loud","Breathe slowly","Tissue","Need space","Hold something"],Comfort),
            ("Everyday actions",["Put in","Take out","Open","Close","Push","Pull","Go in","Go out","Rest quietly","Celebrate"],MoreAction),
            ("Accessories",["Helmet","Umbrella","Wristwatch","Belt","Tie","Ring","Bag","Apron","Suspenders","Life jacket"],Accessory),
            ("Colors",["Red","Blue","Yellow","Green","Orange color","Purple","Pink","Brown","Black","White"],ColorSymbol),
            ("Shapes",["Circle","Square","Triangle","Rectangle","Oval","Diamond","Pentagon","Hexagon","Octagon","Cross shape"],Shape),
            ("Numbers",["One","Two","Three","Four","Five","Six","Seven","Eight","Nine","Ten"],Number)
        };
        var index=offset;
        foreach(var group in groups) for(var i=0;i<group.Labels.Length;i++)
        {
            var xaml=$"<Canvas xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" Width=\"64\" Height=\"64\">{group.Draw(i)}</Canvas>";
            yield return new($"generic-{++index:000}",group.Labels[i],group.Category,xaml);
        }
    }
}

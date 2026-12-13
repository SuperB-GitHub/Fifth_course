namespace Лабораторная_работа_3;

public sealed record VariantData(
    int VariantNumber,
    string ExpectedWord,
    IReadOnlyList<IReadOnlyList<ShamirShare>> ShamirByChar,
    IReadOnlyList<IReadOnlyList<BlakleyShare>> BlakleyByChar
);

public static class VariantCatalog
{
    public static IReadOnlyDictionary<int, VariantData> Variants { get; } = BuildVariants();

    private static Dictionary<int, VariantData> BuildVariants()
    {
        var list = new List<VariantData>
        {
            // Вариант 1: АМПУЛА
            FromRows(
                1,
                "АМПУЛА",
                new[]
                {
                    new[] { new ShamirShare(3, 576), new ShamirShare(3, 588), new ShamirShare(3, 591), new ShamirShare(3, 595), new ShamirShare(3, 587), new ShamirShare(3, 576) },
                    new[] { new ShamirShare(4, 828), new ShamirShare(4, 840), new ShamirShare(4, 843), new ShamirShare(4, 847), new ShamirShare(4, 839), new ShamirShare(4, 828) },
                    new[] { new ShamirShare(5, 1142), new ShamirShare(5, 1154), new ShamirShare(5, 1157), new ShamirShare(5, 1161), new ShamirShare(5, 1153), new ShamirShare(5, 1142) },
                    new[] { new ShamirShare(9, 3018), new ShamirShare(9, 3030), new ShamirShare(9, 3033), new ShamirShare(9, 3037), new ShamirShare(9, 3029), new ShamirShare(9, 3018) },
                    new[] { new ShamirShare(12, 5076), new ShamirShare(12, 5088), new ShamirShare(12, 5091), new ShamirShare(12, 5095), new ShamirShare(12, 5087), new ShamirShare(12, 5076) },
                },
                new[]
                {
                    new[] { new BlakleyShare(3, 20, 12, 880), new BlakleyShare(3, 20, 12, 916), new BlakleyShare(3, 20, 12, 925), new BlakleyShare(3, 20, 12, 937), new BlakleyShare(3, 20, 12, 913), new BlakleyShare(3, 20, 12, 880) },
                    new[] { new BlakleyShare(24, 2, 17, 4828), new BlakleyShare(24, 2, 17, 5116), new BlakleyShare(24, 2, 17, 5188), new BlakleyShare(24, 2, 17, 5284), new BlakleyShare(24, 2, 17, 5092), new BlakleyShare(24, 2, 17, 4828) },
                    new[] { new BlakleyShare(7, 6, 27, 1716), new BlakleyShare(7, 6, 27, 1800), new BlakleyShare(7, 6, 27, 1821), new BlakleyShare(7, 6, 27, 1849), new BlakleyShare(7, 6, 27, 1793), new BlakleyShare(7, 6, 27, 1716) },
                    new[] { new BlakleyShare(23, 18, 30, 4920), new BlakleyShare(23, 18, 30, 5196), new BlakleyShare(23, 18, 30, 5265), new BlakleyShare(23, 18, 30, 5357), new BlakleyShare(23, 18, 30, 5173), new BlakleyShare(23, 18, 30, 4920) },
                    new[] { new BlakleyShare(10, 9, 15, 2172), new BlakleyShare(10, 9, 15, 2292), new BlakleyShare(10, 9, 15, 2322), new BlakleyShare(10, 9, 15, 2362), new BlakleyShare(10, 9, 15, 2282), new BlakleyShare(10, 9, 15, 2172) },
                }
            ),

            // Вариант 2: АНАЛИЗ
            FromRows(
                2,
                "АНАЛИЗ",
                new[]
                {
                    new[] { new ShamirShare(1, 228), new ShamirShare(1, 241), new ShamirShare(1, 228), new ShamirShare(1, 239), new ShamirShare(1, 236), new ShamirShare(1, 235) },
                    new[] { new ShamirShare(7, 948), new ShamirShare(7, 961), new ShamirShare(7, 948), new ShamirShare(7, 959), new ShamirShare(7, 956), new ShamirShare(7, 955) },
                    new[] { new ShamirShare(8, 1152), new ShamirShare(8, 1165), new ShamirShare(8, 1152), new ShamirShare(8, 1163), new ShamirShare(8, 1160), new ShamirShare(8, 1159) },
                    new[] { new ShamirShare(13, 2532), new ShamirShare(13, 2545), new ShamirShare(13, 2532), new ShamirShare(13, 2543), new ShamirShare(13, 2540), new ShamirShare(13, 2539) },
                    new[] { new ShamirShare(15, 3252), new ShamirShare(15, 3265), new ShamirShare(15, 3252), new ShamirShare(15, 3263), new ShamirShare(15, 3260), new ShamirShare(15, 3259) },
                },
                new[]
                {
                    new[] { new BlakleyShare(15, 21, 21, 3195), new BlakleyShare(15, 21, 21, 3390), new BlakleyShare(15, 21, 21, 3195), new BlakleyShare(15, 21, 21, 3360), new BlakleyShare(15, 21, 21, 3315), new BlakleyShare(15, 21, 21, 3300) },
                    new[] { new BlakleyShare(17, 20, 30, 3634), new BlakleyShare(17, 20, 30, 3855), new BlakleyShare(17, 20, 30, 3634), new BlakleyShare(17, 20, 30, 3821), new BlakleyShare(17, 20, 30, 3770), new BlakleyShare(17, 20, 30, 3753) },
                    new[] { new BlakleyShare(24, 19, 27, 4949), new BlakleyShare(24, 19, 27, 5261), new BlakleyShare(24, 19, 27, 4949), new BlakleyShare(24, 19, 27, 5213), new BlakleyShare(24, 19, 27, 5141), new BlakleyShare(24, 19, 27, 5117) },
                    new[] { new BlakleyShare(30, 8, 29, 6027), new BlakleyShare(30, 8, 29, 6417), new BlakleyShare(30, 8, 29, 6027), new BlakleyShare(30, 8, 29, 6357), new BlakleyShare(30, 8, 29, 6267), new BlakleyShare(30, 8, 29, 6237) },
                }
            ),

            // Вариант 3: БАЛАНС
            FromRows(
                3,
                "БАЛАНС",
                new[]
                {
                    new[] { new ShamirShare(1, 203), new ShamirShare(1, 202), new ShamirShare(1, 213), new ShamirShare(1, 202), new ShamirShare(1, 215), new ShamirShare(1, 219) },
                    new[] { new ShamirShare(2, 219), new ShamirShare(2, 218), new ShamirShare(2, 229), new ShamirShare(2, 218), new ShamirShare(2, 231), new ShamirShare(2, 235) },
                    new[] { new ShamirShare(4, 269), new ShamirShare(4, 268), new ShamirShare(4, 279), new ShamirShare(4, 268), new ShamirShare(4, 281), new ShamirShare(4, 285) },
                    new[] { new ShamirShare(9, 499), new ShamirShare(9, 498), new ShamirShare(9, 509), new ShamirShare(9, 498), new ShamirShare(9, 511), new ShamirShare(9, 515) },
                    new[] { new ShamirShare(10, 563), new ShamirShare(10, 562), new ShamirShare(10, 573), new ShamirShare(10, 562), new ShamirShare(10, 575), new ShamirShare(10, 579) },
                },
                new[]
                {
                    new[] { new BlakleyShare(8, 20, 22, 1756), new BlakleyShare(8, 20, 22, 1748), new BlakleyShare(8, 20, 22, 1836), new BlakleyShare(8, 20, 22, 1748), new BlakleyShare(8, 20, 22, 1852), new BlakleyShare(8, 20, 22, 1884) },
                    new[] { new BlakleyShare(18, 16, 29, 3712), new BlakleyShare(18, 16, 29, 3694), new BlakleyShare(18, 16, 29, 3892), new BlakleyShare(18, 16, 29, 3694), new BlakleyShare(18, 16, 29, 3928), new BlakleyShare(18, 16, 29, 4000) },
                    new[] { new BlakleyShare(19, 14, 14, 3807), new BlakleyShare(19, 14, 14, 3788), new BlakleyShare(19, 14, 14, 3997), new BlakleyShare(19, 14, 14, 3788), new BlakleyShare(19, 14, 14, 4035), new BlakleyShare(19, 14, 14, 4111) },
                    new[] { new BlakleyShare(23, 30, 21, 4685), new BlakleyShare(23, 30, 21, 4662), new BlakleyShare(23, 30, 21, 4915), new BlakleyShare(23, 30, 21, 4662), new BlakleyShare(23, 30, 21, 4961), new BlakleyShare(23, 30, 21, 5053) },
                    new[] { new BlakleyShare(24, 17, 28, 4868), new BlakleyShare(24, 17, 28, 4844), new BlakleyShare(24, 17, 28, 5108), new BlakleyShare(24, 17, 28, 4844), new BlakleyShare(24, 17, 28, 5156), new BlakleyShare(24, 17, 28, 5252) },
                }
            ),

            // Вариант 4: БАРБОС
            FromRows(
                4,
                "БАРБОС",
                new[]
                {
                    new[] { new ShamirShare(2, 217), new ShamirShare(2, 216), new ShamirShare(2, 232), new ShamirShare(2, 217), new ShamirShare(2, 230), new ShamirShare(2, 233) },
                    new[] { new ShamirShare(4, 257), new ShamirShare(4, 256), new ShamirShare(4, 272), new ShamirShare(4, 257), new ShamirShare(4, 270), new ShamirShare(4, 273) },
                    new[] { new ShamirShare(6, 313), new ShamirShare(6, 312), new ShamirShare(6, 328), new ShamirShare(6, 313), new ShamirShare(6, 326), new ShamirShare(6, 329) },
                    new[] { new ShamirShare(7, 347), new ShamirShare(7, 346), new ShamirShare(7, 362), new ShamirShare(7, 347), new ShamirShare(7, 360), new ShamirShare(7, 363) },
                    new[] { new ShamirShare(8, 385), new ShamirShare(8, 384), new ShamirShare(8, 400), new ShamirShare(8, 385), new ShamirShare(8, 398), new ShamirShare(8, 401) },
                },
                new[]
                {
                    new[] { new BlakleyShare(2, 28, 12, 678), new BlakleyShare(2, 28, 12, 676), new BlakleyShare(2, 28, 12, 708), new BlakleyShare(2, 28, 12, 678), new BlakleyShare(2, 28, 12, 704), new BlakleyShare(2, 28, 12, 710) },
                    new[] { new BlakleyShare(9, 13, 21, 1996), new BlakleyShare(9, 13, 21, 1987), new BlakleyShare(9, 13, 21, 2131), new BlakleyShare(9, 13, 21, 1996), new BlakleyShare(9, 13, 21, 2113), new BlakleyShare(9, 13, 21, 2140) },
                    new[] { new BlakleyShare(29, 16, 16, 5837), new BlakleyShare(29, 16, 16, 5808), new BlakleyShare(29, 16, 16, 6272), new BlakleyShare(29, 16, 16, 5837), new BlakleyShare(29, 16, 16, 6214), new BlakleyShare(29, 16, 16, 6301) },
                    new[] { new BlakleyShare(26, 25, 17, 5329), new BlakleyShare(26, 25, 17, 5303), new BlakleyShare(26, 25, 17, 5719), new BlakleyShare(26, 25, 17, 5329), new BlakleyShare(26, 25, 17, 5667), new BlakleyShare(26, 25, 17, 5745) },
                    new[] { new BlakleyShare(16, 1, 20, 3255), new BlakleyShare(16, 1, 20, 3239), new BlakleyShare(16, 1, 20, 3495), new BlakleyShare(16, 1, 20, 3255), new BlakleyShare(16, 1, 20, 3463), new BlakleyShare(16, 1, 20, 3511) },
                }
            ),

            // Вариант 5: ВАЛЮТА
            FromRows(
                5,
                "ВАЛЮТА",
                new[]
                {
                    new[] { new ShamirShare(1, 204), new ShamirShare(1, 202), new ShamirShare(1, 213), new ShamirShare(1, 232), new ShamirShare(1, 220), new ShamirShare(1, 202) },
                    new[] { new ShamirShare(2, 218), new ShamirShare(2, 216), new ShamirShare(2, 227), new ShamirShare(2, 246), new ShamirShare(2, 234), new ShamirShare(2, 216) },
                    new[] { new ShamirShare(9, 428), new ShamirShare(9, 426), new ShamirShare(9, 437), new ShamirShare(9, 456), new ShamirShare(9, 444), new ShamirShare(9, 426) },
                    new[] { new ShamirShare(12, 578), new ShamirShare(12, 576), new ShamirShare(12, 587), new ShamirShare(12, 606), new ShamirShare(12, 594), new ShamirShare(12, 576) },
                    new[] { new ShamirShare(15, 764), new ShamirShare(15, 762), new ShamirShare(15, 773), new ShamirShare(15, 792), new ShamirShare(15, 780), new ShamirShare(15, 762) },
                },
                new[]
                {
                    new[] { new BlakleyShare(18, 9, 6, 3600), new BlakleyShare(18, 9, 6, 3564), new BlakleyShare(18, 9, 6, 3762), new BlakleyShare(18, 9, 6, 4104), new BlakleyShare(18, 9, 6, 3888), new BlakleyShare(18, 9, 6, 3564) },
                    new[] { new BlakleyShare(7, 6, 20, 1574), new BlakleyShare(7, 6, 20, 1560), new BlakleyShare(7, 6, 20, 1637), new BlakleyShare(7, 6, 20, 1770), new BlakleyShare(7, 6, 20, 1686), new BlakleyShare(7, 6, 20, 1560) },
                    new[] { new BlakleyShare(5, 16, 19, 1237), new BlakleyShare(5, 16, 19, 1227), new BlakleyShare(5, 16, 19, 1282), new BlakleyShare(5, 16, 19, 1377), new BlakleyShare(5, 16, 19, 1317), new BlakleyShare(5, 16, 19, 1227) },
                    new[] { new BlakleyShare(13, 13, 5, 2645), new BlakleyShare(13, 13, 5, 2619), new BlakleyShare(13, 13, 5, 2762), new BlakleyShare(13, 13, 5, 3009), new BlakleyShare(13, 13, 5, 2853), new BlakleyShare(13, 13, 5, 2619) },
                    new[] { new BlakleyShare(17, 2, 17, 3463), new BlakleyShare(17, 2, 17, 3429), new BlakleyShare(17, 2, 17, 3616), new BlakleyShare(17, 2, 17, 3939), new BlakleyShare(17, 2, 17, 3735), new BlakleyShare(17, 2, 17, 3429) },
                }
            ),

            // Вариант 6: ВЕТХИЙ
            FromRows(
                6,
                "ВЕТХИЙ",
                new[]
                {
                    new[] { new ShamirShare(1, 209), new ShamirShare(1, 212), new ShamirShare(1, 225), new ShamirShare(1, 228), new ShamirShare(1, 215), new ShamirShare(1, 216) },
                    new[] { new ShamirShare(2, 230), new ShamirShare(2, 233), new ShamirShare(2, 246), new ShamirShare(2, 249), new ShamirShare(2, 236), new ShamirShare(2, 237) },
                    new[] { new ShamirShare(9, 545), new ShamirShare(9, 548), new ShamirShare(9, 561), new ShamirShare(9, 564), new ShamirShare(9, 551), new ShamirShare(9, 552) },
                    new[] { new ShamirShare(12, 770), new ShamirShare(12, 773), new ShamirShare(12, 786), new ShamirShare(12, 789), new ShamirShare(12, 776), new ShamirShare(12, 777) },
                    new[] { new ShamirShare(15, 1049), new ShamirShare(15, 1052), new ShamirShare(15, 1065), new ShamirShare(15, 1068), new ShamirShare(15, 1055), new ShamirShare(15, 1056) },
                },
                new[]
                {
                    new[] { new BlakleyShare(18, 9, 6, 3600), new BlakleyShare(18, 9, 6, 3654), new BlakleyShare(18, 9, 6, 3888), new BlakleyShare(18, 9, 6, 3942), new BlakleyShare(18, 9, 6, 3708), new BlakleyShare(18, 9, 6, 3726) },
                    new[] { new BlakleyShare(7, 6, 20, 1574), new BlakleyShare(7, 6, 20, 1595), new BlakleyShare(7, 6, 20, 1686), new BlakleyShare(7, 6, 20, 1707), new BlakleyShare(7, 6, 20, 1616), new BlakleyShare(7, 6, 20, 1623) },
                    new[] { new BlakleyShare(5, 16, 19, 1237), new BlakleyShare(5, 16, 19, 1252), new BlakleyShare(5, 16, 19, 1317), new BlakleyShare(5, 16, 19, 1332), new BlakleyShare(5, 16, 19, 1267), new BlakleyShare(5, 16, 19, 1272) },
                    new[] { new BlakleyShare(13, 13, 5, 2645), new BlakleyShare(13, 13, 5, 2684), new BlakleyShare(13, 13, 5, 2853), new BlakleyShare(13, 13, 5, 2892), new BlakleyShare(13, 13, 5, 2723), new BlakleyShare(13, 13, 5, 2736) },
                    new[] { new BlakleyShare(17, 2, 17, 3463), new BlakleyShare(17, 2, 17, 3514), new BlakleyShare(17, 2, 17, 3735), new BlakleyShare(17, 2, 17, 3786), new BlakleyShare(17, 2, 17, 3565), new BlakleyShare(17, 2, 17, 3582) },
                }
            ),

            // Вариант 7: ГАВАНЬ
            FromRows(
                7,
                "ГАВАНЬ",
                new[]
                {
                    new[] { new ShamirShare(2, 203), new ShamirShare(2, 200), new ShamirShare(2, 202), new ShamirShare(2, 200), new ShamirShare(2, 213), new ShamirShare(2, 228) },
                    new[] { new ShamirShare(4, 219), new ShamirShare(4, 216), new ShamirShare(4, 218), new ShamirShare(4, 216), new ShamirShare(4, 229), new ShamirShare(4, 244) },
                    new[] { new ShamirShare(6, 243), new ShamirShare(6, 240), new ShamirShare(6, 242), new ShamirShare(6, 240), new ShamirShare(6, 253), new ShamirShare(6, 268) },
                    new[] { new ShamirShare(8, 275), new ShamirShare(8, 272), new ShamirShare(8, 274), new ShamirShare(8, 272), new ShamirShare(8, 285), new ShamirShare(8, 300) },
                    new[] { new ShamirShare(14, 419), new ShamirShare(14, 416), new ShamirShare(14, 418), new ShamirShare(14, 416), new ShamirShare(14, 429), new ShamirShare(14, 444) },
                },
                new[]
                {
                    new[] { new BlakleyShare(2, 29, 12, 455), new BlakleyShare(2, 29, 12, 449), new BlakleyShare(2, 29, 12, 453), new BlakleyShare(2, 29, 12, 449), new BlakleyShare(2, 29, 12, 475), new BlakleyShare(2, 29, 12, 505) },
                    new[] { new BlakleyShare(29, 8, 1, 5666), new BlakleyShare(29, 8, 1, 5579), new BlakleyShare(29, 8, 1, 5637), new BlakleyShare(29, 8, 1, 5579), new BlakleyShare(29, 8, 1, 5956), new BlakleyShare(29, 8, 1, 6391) },
                    new[] { new BlakleyShare(24, 1, 9, 4708), new BlakleyShare(24, 1, 9, 4636), new BlakleyShare(24, 1, 9, 4684), new BlakleyShare(24, 1, 9, 4636), new BlakleyShare(24, 1, 9, 4948), new BlakleyShare(24, 1, 9, 5308) },
                    new[] { new BlakleyShare(29, 23, 8, 5702), new BlakleyShare(29, 23, 8, 5615), new BlakleyShare(29, 23, 8, 5673), new BlakleyShare(29, 23, 8, 5615), new BlakleyShare(29, 23, 8, 5992), new BlakleyShare(29, 23, 8, 6427) },
                    new[] { new BlakleyShare(27, 10, 8, 5299), new BlakleyShare(27, 10, 8, 5218), new BlakleyShare(27, 10, 8, 5272), new BlakleyShare(27, 10, 8, 5218), new BlakleyShare(27, 10, 8, 5569), new BlakleyShare(27, 10, 8, 5974) },
                }
            ),

            // Вариант 8: ГАЗЕЛЬ
            FromRows(
                8,
                "ГАЗЕЛЬ",
                new[]
                {
                    new[] { new ShamirShare(1, 208), new ShamirShare(1, 205), new ShamirShare(1, 212), new ShamirShare(1, 216), new ShamirShare(1, 210), new ShamirShare(1, 233) },
                    new[] { new ShamirShare(2, 229), new ShamirShare(2, 226), new ShamirShare(2, 233), new ShamirShare(2, 231), new ShamirShare(2, 237), new ShamirShare(2, 254) },
                    new[] { new ShamirShare(3, 258), new ShamirShare(3, 255), new ShamirShare(3, 262), new ShamirShare(3, 260), new ShamirShare(3, 266), new ShamirShare(3, 283) },
                    new[] { new ShamirShare(5, 340), new ShamirShare(5, 337), new ShamirShare(5, 344), new ShamirShare(5, 342), new ShamirShare(5, 348), new ShamirShare(5, 365) },
                    new[] { new ShamirShare(8, 523), new ShamirShare(8, 520), new ShamirShare(8, 527), new ShamirShare(8, 531), new ShamirShare(8, 525), new ShamirShare(8, 548) },
                },
                new[]
                {
                    new[] { new BlakleyShare(5, 25, 20, 1255), new BlakleyShare(5, 25, 20, 1240), new BlakleyShare(5, 25, 20, 1275), new BlakleyShare(5, 25, 20, 1265), new BlakleyShare(5, 25, 20, 1295), new BlakleyShare(5, 25, 20, 1380) },
                    new[] { new BlakleyShare(30, 28, 17, 6115), new BlakleyShare(30, 28, 17, 6025), new BlakleyShare(30, 28, 17, 6235), new BlakleyShare(30, 28, 17, 6175), new BlakleyShare(30, 28, 17, 6355), new BlakleyShare(30, 28, 17, 6865) },
                    new[] { new BlakleyShare(23, 15, 17, 4698), new BlakleyShare(23, 15, 17, 4629), new BlakleyShare(23, 15, 17, 4790), new BlakleyShare(23, 15, 17, 4744), new BlakleyShare(23, 15, 17, 4882), new BlakleyShare(23, 15, 17, 5273) },
                    new[] { new BlakleyShare(30, 16, 5, 5959), new BlakleyShare(30, 16, 5, 5869), new BlakleyShare(30, 16, 5, 6079), new BlakleyShare(30, 16, 5, 6019), new BlakleyShare(30, 16, 5, 6199), new BlakleyShare(30, 16, 5, 6709) },
                    new[] { new BlakleyShare(28, 11, 19, 5675), new BlakleyShare(28, 11, 19, 5591), new BlakleyShare(28, 11, 19, 5787), new BlakleyShare(28, 11, 19, 5731), new BlakleyShare(28, 11, 19, 5899), new BlakleyShare(28, 11, 19, 6375) },
                }
            ),
        };

        return list.ToDictionary(v => v.VariantNumber);
    }

    private static VariantData FromRows(
        int variantNumber,
        string expectedWord,
        ShamirShare[][] shamirRows,
        BlakleyShare[][] blakleyRows)
    {
        int charCount = shamirRows[0].Length;
        var shamirByChar = new List<IReadOnlyList<ShamirShare>>(charCount);
        for (int col = 0; col < charCount; col++)
        {
            var colShares = new List<ShamirShare>(shamirRows.Length);
            for (int row = 0; row < shamirRows.Length; row++)
                colShares.Add(shamirRows[row][col]);
            shamirByChar.Add(colShares);
        }

        int blakleyCharCount = blakleyRows[0].Length;
        var blakleyByChar = new List<IReadOnlyList<BlakleyShare>>(blakleyCharCount);
        for (int col = 0; col < blakleyCharCount; col++)
        {
            var colShares = new List<BlakleyShare>(blakleyRows.Length);
            for (int row = 0; row < blakleyRows.Length; row++)
                colShares.Add(blakleyRows[row][col]);
            blakleyByChar.Add(colShares);
        }

        return new VariantData(variantNumber, expectedWord, shamirByChar, blakleyByChar);
    }
}
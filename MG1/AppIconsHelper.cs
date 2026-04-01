using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace PMapp
{
    public static class AppIconsHelper
    {
        // Main Icons
        // FuelDepICON must be a valid .ico file added as Resource
        public static Icon appIco
        {
            get
            {
                using (var ms = new MemoryStream(Properties.Resources.FuelDepICON))
                {
                    return new Icon(ms);
                }
            }
        }

        public static Image badgeIco => Properties.Resources.BadgeIcon;
        public static Image searchIco => Properties.Resources.SearchIcon;
        public static Image homeIcoBlack => Properties.Resources.HomeIcon;
        public static Image homeIcoSBlue => Properties.Resources.HomeSBIcon;
        public static Image peopleIcoBlack => Properties.Resources.PeopleIcon;
        public static Image peopleIcoSBlue => Properties.Resources.PeopleSBIcon;
        public static Image prisonIcoBlack => Properties.Resources.handcuffs;
        public static Image prisonIcoSBlue => Properties.Resources.HandcuffsSBIcon;
        public static Image mentalIcoBlack => Properties.Resources.MentalIcon;
        public static Image mentalIcoSBlue => Properties.Resources.MentalSBIcon;
        public static Image absentIcoBlack => Properties.Resources.AbsentIcon;
        public static Image absentIcoSBlue => Properties.Resources.AbsentSBIcon;

        // Degrees Icons
        public static Image _00 => Properties.Resources._00;
        public static Image _01 => Properties.Resources._01;
        public static Image _02 => Properties.Resources._02;
        public static Image _03 => Properties.Resources._03;
        public static Image _04 => Properties.Resources._04;
        public static Image _05 => Properties.Resources._05;

        // Ranks Icons
        public static Image _1 => Properties.Resources._1;
        public static Image _2 => Properties.Resources._2;
        public static Image _3 => Properties.Resources._3;
        public static Image _4 => Properties.Resources._4;
        public static Image _5 => Properties.Resources._5;
        public static Image _6 => Properties.Resources._6;
        public static Image _7 => Properties.Resources._7;
        public static Image _8 => Properties.Resources._8;

        private static readonly Dictionary<string, Image> rankMap = new()
        {
            // صف ضباط وجنود
            { "جندي", _00 },
            { "عريف", _01 },
            { "رقيب", _02 },
            { "رقيب أول", _03 },
            { "مساعد", _04 },
            { "مساعد أول", _05 },

            // الضباط العاملة
            { "ملازم", _1 },
            { "ملازم أول", _2 },
            { "نقيب", _3 },
            { "رائد", _4 },
            { "مقدم", _5 },
            { "عقيد", _6 },
            { "عميد", _7 },
            { "لواء", _8 },

            // الضباط العاملة أح (أركان حرب)
            { "نقيب أح", _3 },
            { "رائد أح", _4 },
            { "مقدم أح", _5 },
            { "عقيد أح", _6 },
            { "عميد أح", _7 },
            { "لواء أح", _8 },

            // الضباط الفنية
            { "ملازم فني", _1 },
            { "نقيب فني", _3 },
            { "رائد فني", _4 },
            { "مقدم فني", _5 },
            { "عقيد فني", _6 },
            { "عميد فني", _7 },
            { "لواء فني", _8 },

            // الضباط الاحتياط
            { "ملازم إحتياط", _1 },
            { "ملازم أول إحتياط", _2 },

            // الضباط الشرف
            { "ملازم شرف", _1 },
            { "ملازم أول شرف", _2 },
            { "نقيب شرف", _3 },
            { "رائد شرف", _4 }
        };

        /// <summary>
        /// Get the rank image for a given rank name.
        /// Returns null if not found.
        /// </summary>
        public static Image GetRankIcon(string rankName)
        {
            if (string.IsNullOrEmpty(rankName))
                return null;

            if (rankMap.TryGetValue(rankName, out var icon))
                return icon;

            return null;
        }
    }
}

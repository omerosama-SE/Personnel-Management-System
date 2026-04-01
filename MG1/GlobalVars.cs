using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMapp
{
    public static class GlobalVars
    {

        public static string activeCode { get; set; }
        public static string judgeNotes { get; set; }



        public static DateTime manualDate { get; set; }
        public static string userRole { get; set; }
        public static string Loginrole { get; set; }

        public static string iD { get; set; }
        public static string personID { get; set; }
        public static string name { get; set; }
        public static int activeIndex { get; set; }
        public static string activeUnitName { get; set; }


        // for edit all of tables
        public static string selectedNum { get; set; }

        public static string fromYear { get; set; }
        public static string fromMonth { get; set; }
        public static string fromDay { get; set; }

        public static string toYear { get; set; }
        public static string toMonth { get; set; }
        public static string toDay { get; set; }
        public static string selectedBreakType { get; set; }
        public static string selectedBreakReward { get; set; }
        public static string selectedBreakPen { get; set; }
        public static string selectedBreakComm { get; set; }

        public static string selectedJReason { get; set; }
        public static string selectedJPeriod { get; set; }
        public static string selectedJComm { get; set; }
        public static string selectedJName { get; set; }
        public static string selectedJXunit { get; set; }
        public static string selectedJNotes { get; set; }
        public static string selectedJIdent { get; set; }


        public static string selectedWorkIN { get; set; }

        public static string selectedWorkOUT { get; set; }
        public static string selectedLevel { get; set; }
        public static string selectedMartial { get; set; }
        public static string selectedCause { get; set; }
        public static string selectedCauseSolution { get; set; }



        public static DateTime ComeAfterAbsenceDate { get;  set; }
        public static string AbsenceHour { get; set; }

        public static DateTime AbsenceVSbackDate { get; set; }


        public static string selectedTestParameter1 { get; set; }
        public static string selectedTestParameter2 { get; set; }
        public static string selectedTestParameter3 { get; set; }
        public static string selectedTestParameter4 { get; set; }



        //ALL
        public static int unitTotal { get; set; }
        public static int unitTotalExist { get; set; }
        public static int unitTotalNonExist { get; set; }

        //OFFICERS
        public static int unitTotalA { get; set; }
        public static int unitTotalExistA { get; set; }
        public static int unitTotalNonExistA { get; set; }

        //SUB-OFFICERS
        public static int unitTotalB { get; set; }
        public static int unitTotalExistB { get; set; }
        public static int unitTotalNonExistB { get; set; }

        //SOLDIERS
        public static int unitTotalC { get; set; }
        public static int unitTotalExistC { get; set; }
        public static int unitTotalNonExistC { get; set; }


        public static double unitAverageSuccessPercentFit { get; set; }
        public static double unitAverageSuccessPercentSht { get; set; }


        public static int mgTot { get; set; }
        public static int mgExi { get; set; }
        public static int mgAbs { get; set; }

        public static int msTot { get; set; }
        public static int msExi { get; set; }
        public static int msAbs { get; set; }

        public static int ktTot { get; set; }
        public static int ktExi { get; set; }
        public static int ktAbs { get; set; }

        
    }
}

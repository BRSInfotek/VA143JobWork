using System;
using System.Data;
using System.Text;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.Utility;

namespace VA143.Model
{
    public class MVA143JobWorkRequisitionLine : X_VA143_JobWorkRequisitionLine
    {
        public MVA143JobWorkRequisitionLine(Ctx ctx, int VA143_JobWorkRequisitionLine_ID, Trx trxName)
            : base(ctx, VA143_JobWorkRequisitionLine_ID, trxName)
        {
        }

        public MVA143JobWorkRequisitionLine(Ctx ctx, DataRow rs, Trx trxName)
            : base(ctx, rs, trxName)
        {
        }

        protected override bool AfterSave(bool newRecord, bool success)
        {
            if (!success)
                return false;

            UpdateHeaderTotalLines();
            return true;
        }

        private void UpdateHeaderTotalLines()
        {
            // Calculate total lines
            string sqlTotal = @"SELECT COALESCE(ROUND(SUM(LineNetAmt), 2), 0)
                                FROM VA143_JobWorkRequisitionLine
                                WHERE VA143_JobWorkRequisition_ID = " + GetVA143_JobWorkRequisition_ID();

            decimal totalLines = Util.GetValueOfDecimal(DB.ExecuteScalar(sqlTotal, null, Get_TrxName()));

            if (totalLines == null)
                totalLines = Env.ZERO;

            // Update header
            string updateSQL = @"UPDATE VA143_JobWorkRequisition SET TotalLines = " + totalLines +
                                 " WHERE VA143_JobWorkRequisition_ID = " + GetVA143_JobWorkRequisition_ID();

            int no = DB.ExecuteQuery(updateSQL, null, Get_TrxName());

            log.Info("Updated TotalLines for VA143_JobWorkRequisition_ID="
                + GetVA143_JobWorkRequisition_ID()
                + " with value=" + totalLines + ", rows affected=" + no);
        }

        protected override bool BeforeSave(bool newRecord)
        {
            // Get Line No if not set
            if (GetLine() == 0)
            {
                string sql = @"SELECT COALESCE(MAX(Line),0)+10 
                               FROM VA143_JobWorkRequisitionLine 
                               WHERE VA143_JobWorkRequisition_ID=" + GetVA143_JobWorkRequisition_ID();

                int ii = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
                SetLine(ii);
            }
            return true;
        }
    }
}

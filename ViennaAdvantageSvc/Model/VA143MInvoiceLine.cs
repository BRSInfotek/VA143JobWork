using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VAdvantage.DataBase;
using VAdvantage.Model;
using VAdvantage.Utility;

namespace VA143Svc.Model
{
    public class VA143MInvoiceLine : ModelActions
    {
        private MInvoiceLine mInvLine;

        public VA143MInvoiceLine(PO invoiceLine)

        {

            mInvLine = (MInvoiceLine)invoiceLine;

        }

        public override bool BeforeSave(bool newRecord, out bool skipBase)
        {
            skipBase = true;

            decimal chargeAmt = Util.GetValueOfDecimal(DB.ExecuteScalar("SELECT Price FROM VA143_JobWorkInOutLine WHERE " +
                "VA143_JobWorkInOutLine_ID=" + mInvLine.Get_ValueAsInt("VA143_JobWorkInOutLine_ID")));

            decimal difference = decimal.Subtract(Util.GetValueOfDecimal(mInvLine.GetPriceEntered()), chargeAmt);
            
            mInvLine.Set_ValueNoCheck("DifferenceAmt", decimal.Multiply(difference, mInvLine.GetQtyInvoiced()));

            return true; 

        }

        public override Ctx GetCtx()
        {
            throw new NotImplementedException();
        }

        public override Trx GetTrx()
        {
            throw new NotImplementedException();
        }
    }
}

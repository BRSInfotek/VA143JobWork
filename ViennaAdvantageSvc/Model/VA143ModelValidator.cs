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
    public class VA143ModelValidator : ModelValidator
    {
        int AD_Client_ID = 0; 
        public void BindModelAction(PO po)
        {
            if (po is MInvoiceLine)
                po.ModelAction = new VA143MInvoiceLine(po);
        }

        public string DocValidate(PO po, int docTiming)
        {
            return "";
        }

        public int GetAD_Client_ID()
        {
            return AD_Client_ID;
        }

        public void Initialize(ModelValidationEngine engine, int ClientId)
        {
            AD_Client_ID = ClientId;
            //engine.AddModelChange(X_C_InvoiceLine.Table_Name, this);
            engine.AddModelAction(X_C_InvoiceLine.Table_Name, this);
        }

        public string Login(int AD_Org_ID, int AD_Role_ID, int AD_User_ID)
        {
            return "";
        }

        public string ModelChange(PO po, int changeType)
        {
            return "";
        }
    }
}

using VAdvantage.Utility;
using VAdvantage.DataBase;
using System.Data;

namespace VA143.Model
{
    class MVA143JobWorkInOutLine : X_VA143_JobWorkInOutLine
    {
        private MVA143JobWorkInOut _parent = null;
        /***
      * 	Standard Constructor
      *	@param ctx context
      *	@param X_VA143_JobWorkInOutLine_ID User
      *	@param trxName trx
      */
        public MVA143JobWorkInOutLine(Ctx ctx, int VA143_JobWorkInOutLine_ID, Trx trxName)
            : base(ctx, VA143_JobWorkInOutLine_ID, trxName)
        {

        }

        /**
         * 	Load Constructor
         *	@param ctx context
         *	@param dr result set
         *	@param trxName trx
         */
        public MVA143JobWorkInOutLine(Ctx ctx, DataRow dr, Trx trxName)
            : base(ctx, dr, trxName)
        {

        }

        public MVA143JobWorkInOutLine(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }


        public MVA143JobWorkInOut GetParent()
        {
            if (_parent == null)
                _parent = new MVA143JobWorkInOut(GetCtx(), GetVA143_JobWorkInOut_ID(), Get_TrxName());
            return _parent;
        }

        public MVA143JobWorkInOutLine(MVA143JobWorkInOut inout)
          : this(inout.GetCtx(), 0, inout.Get_TrxName())
        {

            SetClientOrg(inout);
            SetVA143_JobWorkInOut_ID(inout.GetVA143_JobWorkInOut_ID());
            _parent = inout;
        }

        protected override bool BeforeSave(bool newRecord)
        {
            //MVA143JobWorkInOut jobworkInOut = GetParent();
            //if()
            //MVA143JobWorkOrderLine jobOrderline = new MVA143JobWorkOrderLine(GetCtx(), GetVA143_JobWorkOrderLine_ID(), null); 
            return true;
        }
    }
}

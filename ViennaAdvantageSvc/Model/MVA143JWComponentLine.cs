using VAdvantage.Utility;
using VAdvantage.DataBase;
using System.Data;

namespace VA143.Model
{
    class MVA143JWComponentLine : X_VA143_JWComponentLine
    {
        /***
      * 	Standard Constructor
      *	@param ctx context
      *	@param X_VA143_JobWorkInOut_ID User
      *	@param trxName trx
      */
        public MVA143JWComponentLine(Ctx ctx, int VA143_JWComponentLine_ID, Trx trxName)
            : base(ctx, VA143_JWComponentLine_ID, trxName)
        {

        }

        /**
         * 	Load Constructor
         *	@param ctx context
         *	@param dr result set
         *	@param trxName trx
         */
        public MVA143JWComponentLine(Ctx ctx, DataRow dr, Trx trxName)
            : base(ctx, dr, trxName)
        {

        }
    }
}

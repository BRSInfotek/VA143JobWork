using VAdvantage.Utility;
using VAdvantage.DataBase;
using System.Data;
using System;
using VAdvantage.Logging;
using System.Collections.Generic;

namespace VA143.Model
{
    class MVA143JWInOutLineMA : X_VA143_JWInOutLineMA
    {
        private static VLogger _log = VLogger.GetVLogger(typeof(MVA143JWInOutLineMA).FullName);

        /***
      * 	Standard Constructor
      *	@param ctx context
      *	@param X_VA143_JobWorkInOut_ID User
      *	@param trxName trx
      */
        public MVA143JWInOutLineMA(Ctx ctx, int VA143_JWInOutLineMA_ID, Trx trxName)
            : base(ctx, VA143_JWInOutLineMA_ID, trxName)
        {

        }

        /**
         * 	Load Constructor
         *	@param ctx context
         *	@param dr result set
         *	@param trxName trx
         */
        public MVA143JWInOutLineMA(Ctx ctx, DataRow dr, Trx trxName)
            : base(ctx, dr, trxName)
        {

        }

        public MVA143JWInOutLineMA(MVA143JobWorkInOutLine parent, int M_AttributeSetInstance_ID, Decimal movementQty, DateTime? MMPloicyDate)
            : this(parent.GetCtx(), 0, parent.Get_TrxName())
        {
            SetClientOrg(parent);
            SetVA143_JobWorkInOutLine_ID(parent.GetVA143_JobWorkInOutLine_ID());
            //
            SetM_AttributeSetInstance_ID(M_AttributeSetInstance_ID);
            SetMovementQty(movementQty);
            if (MMPloicyDate == null)
            {
                MMPloicyDate = parent.GetParent().GetMovementDate();
            }
            SetMMPolicyDate(MMPloicyDate);
        }

        public static int DeleteJobWorkInOutLineMA(int VA143_JobWorkInOutLine_ID, Trx trxName)
        {
            String sql = "DELETE FROM VA143_JWInOutLineMA ma WHERE EXISTS "
                + "(SELECT * FROM VA143_JobWorkInOutLine l WHERE l.VA143_JobWorkInOutLine_ID=ma.VA143_JobWorkInOutLine_ID"
                + " AND VA143_JobWorkInOutLine_ID=" + VA143_JobWorkInOutLine_ID + ")";
            return DB.ExecuteQuery(sql, null, trxName);
        }

        public static MVA143JWInOutLineMA GetOrCreate(MVA143JobWorkInOutLine line, int M_AttributeSetInstance_ID, Decimal MovementQty, DateTime? DateMaterialPolicy)
        {
            MVA143JWInOutLineMA retValue = null;
            String sql = "SELECT * FROM VA143_JWInOutLineMA " +
                         @" WHERE  VA143_JobWorkInOutLine_ID = " + line.GetVA143_JobWorkInOutLine_ID() +
                         @" AND MMPolicyDate = " + GlobalVariable.TO_DATE(DateMaterialPolicy, true) + @" AND ";
            if (M_AttributeSetInstance_ID == 0)
                sql += "(M_AttributeSetInstance_ID=" + M_AttributeSetInstance_ID + " OR M_AttributeSetInstance_ID IS NULL)";
            else
                sql += "M_AttributeSetInstance_ID=" + M_AttributeSetInstance_ID;
            DataTable dt = null;
            IDataReader idr = null;
            try
            {
                idr = DB.ExecuteReader(sql, null, line.Get_Trx());
                dt = new DataTable();
                dt.Load(idr);
                idr.Close();
                foreach (DataRow dr in dt.Rows)
                {
                    retValue = new MVA143JWInOutLineMA(line.GetCtx(), dr, line.Get_Trx());
                }
            }
            catch (Exception ex)
            {
                if (idr != null)
                {
                    idr.Close();
                }
                _log.Log(Level.SEVERE, sql, ex);
            }
            finally
            {
                if (idr != null)
                {
                    idr.Close();
                }
                dt = null;
            }
            if (retValue == null)
                retValue = new MVA143JWInOutLineMA(line, M_AttributeSetInstance_ID, MovementQty, DateMaterialPolicy);
            else
                retValue.SetMovementQty(Decimal.Add(retValue.GetMovementQty(), MovementQty));
            return retValue;
        }

        public static MVA143JWInOutLineMA[] Get(Ctx ctx, int VA143_JobWorkInOutLine_ID, Trx trxName)
        {
            List<MVA143JWInOutLineMA> list = new List<MVA143JWInOutLineMA>();
            String sql = "SELECT * FROM VA143_JWInOutLineMA WHERE VA143_JobWorkInOutLine_ID=" + VA143_JobWorkInOutLine_ID;
            DataSet ds = null;
            try
            {
                ds = DB.ExecuteDataset(sql, null, trxName);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = ds.Tables[0].Rows[i];
                    list.Add(new MVA143JWInOutLineMA(ctx, dr, trxName));
                }
                ds = null;
            }
            catch (Exception e)
            {
                _log.Log(Level.SEVERE, sql, e);
            }
            MVA143JWInOutLineMA[] retValue = new MVA143JWInOutLineMA[list.Count];
            retValue = list.ToArray();
            return retValue;
        }
    }
}

/** 
  *    Sample Class for Callout
       MPC--> refers to Module Prefix Code
  */
/*Module Name space initialization*/
; VA143 = window.VA143 || {};

; (function (VA143, $) {

    var Level = VIS.Logging.Level;
    var Util = VIS.Utility.Util;

    //1
    /* Sample Start */


    /**
    *  Callout Class
      -   must call this function
             VIS.CalloutEngine.call(this, [className]);
    */
    function VA143CalloutJobWorkInOut() {
        VIS.CalloutEngine.call(this, "VA143.VA143CalloutJobWorkInOut"); // must call base class (CalloutEngine)
    };
    /**
     * Inherit CalloutEngine Class 
     *VIS.Utility.inheritPrototype([Callout class Name], VIS.CalloutEngine)
     */
    VIS.Utility.inheritPrototype(VA143CalloutJobWorkInOut, VIS.CalloutEngine);//must inheirt Base class CalloutEngine


  

    /**
 *  Callout function
 *  path : VA143.Model.VA143CalloutJobWorkInOut.setFromJobWorkOrder
 */
    VA143CalloutJobWorkInOut.prototype.setFromJobWorkOrder = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            mTab.setValue("C_BPartner_ID", null);
            mTab.setValue("C_BPartner_Location_ID", null);
            mTab.setValue("AD_User_ID", null);
            mTab.setValue("M_Warehouse_ID", null);
            mTab.setValue("VA143_PriorityRule", null);
            mTab.setValue("C_Currency_ID", null);
            mTab.setValue("C_ConversionType_ID", null);
            mTab.setValue("MovementDate", null);
            mTab.setValue("DateAcct", null);
            return "";
        } 
        this.setCalloutActive(true);
        try {
            if (mTab.getValue("VA143_JobWorkOrder_ID") != null) {
                var result = VIS.dataContext.getJSONRecord("VA143JobWorkInOut/GetFromJobWorkOrder", value.toString());
                if (result != null) {
                    mTab.setValue("C_BPartner_ID", result["C_BPartner_ID"]);
                    mTab.setValue("C_BPartner_Location_ID", result["C_BPartner_Location_ID"]);
                    mTab.setValue("AD_User_ID", result["AD_User_ID"]);
                    mTab.setValue("M_Warehouse_ID", result["M_Warehouse_ID"]);
                    mTab.setValue("VA143_PriorityRule", result["VA143_PriorityRule"]);
                    mTab.setValue("C_Currency_ID", result["C_Currency_ID"]);
                    mTab.setValue("C_ConversionType_ID", result["C_ConversionType_ID"]);
                    mTab.setValue("MovementDate", result["DateOrdered"]);
                    mTab.setValue("DateAcct", result["CurrentDate"]);
                }
                else {
                    mTab.setValue("C_BPartner_ID", null);
                    mTab.setValue("C_BPartner_Location_ID", null);
                    mTab.setValue("AD_User_ID", null);
                    mTab.setValue("M_Warehouse_ID", null);
                    mTab.setValue("VA143_PriorityRule", null);
                    mTab.setValue("C_Currency_ID", null);
                    mTab.setValue("C_ConversionType_ID", null);
                    mTab.setValue("MovementDate", null);
                    mTab.setValue("DateAcct", null);
                }
            }
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }

        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    /**
*  Callout function
*  path : VA143.Model.VA143CalloutJobWorkInOut.setFromJobWorkOrderLine
*/
    VA143CalloutJobWorkInOut.prototype.setFromJobWorkOrderLine = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            mTab.setValue("M_Product_ID", null);
            mTab.setValue("C_Charge_ID", null);
            mTab.setValue("Price", null);
            mTab.setValue("M_AttributeSetInstance_ID", null);
            mTab.setValue("C_UOM_ID", null);
            mTab.setValue("QtyEntered", null);
            mTab.setValue("MovementQty", null);
            return "";
        }
        this.setCalloutActive(true);
        try {
            if (mTab.getValue("VA143_JobWorkOrderLine_ID") != null) {
                var result = VIS.dataContext.getJSONRecord("VA143JobWorkInOut/GetFromJobWorkOrderLine", value.toString());
                if (result != null) {
                    mTab.setValue("M_Product_ID", result["M_Product_ID"]);
                    mTab.setValue("C_Charge_ID", result["C_Charge_ID"]);
                    mTab.setValue("Price", result["Price"]);
                    mTab.setValue("M_AttributeSetInstance_ID", result["M_AttributeSetInstance_ID"]);
                    mTab.setValue("C_UOM_ID", result["C_UOM_ID"]);
                    mTab.setValue("QtyEntered", result["QtyEntered"]);
                    mTab.setValue("MovementQty", result["MovementQty"]);
                }
                else {
                    mTab.setValue("M_Product_ID", null);
                    mTab.setValue("C_Charge_ID", null);
                    mTab.setValue("Price", null);
                    mTab.setValue("M_AttributeSetInstance_ID", null);
                    mTab.setValue("C_UOM_ID", null);
                    mTab.setValue("QtyEntered", null);
                    mTab.setValue("MovementQty", null);
                }
            }
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    /**
*  Callout function
*  path : VA143.Model.VA143CalloutJobWorkInOut.setFromComponentLine
*/
    VA143CalloutJobWorkInOut.prototype.setFromComponentLine = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            mTab.setValue("M_Product_ID", null);
            mTab.setValue("Line", null);
            mTab.setValue("C_Charge_ID", null);
            mTab.setValue("M_AttributeSetInstance_ID", null);
            mTab.setValue("C_UOM_ID", null);
            mTab.setValue("QtyEntered", null);
            mTab.setValue("MovementQty", null);
            return "";
        }
        this.setCalloutActive(true);
        try {
            if (mTab.getValue("VA143_JobWorkOrderLine_ID") != null) {
                var result = VIS.dataContext.getJSONRecord("VA143JobWorkInOut/GetFromComponentLine", value.toString());
                if (result != null) {
                    mTab.setValue("M_Product_ID", result["M_Product_ID"]);
                    mTab.setValue("Line", result["Line"]);
                    mTab.setValue("C_Charge_ID", result["C_Charge_ID"]);
                    mTab.setValue("M_AttributeSetInstance_ID", result["M_AttributeSetInstance_ID"]);
                    mTab.setValue("C_UOM_ID", result["C_UOM_ID"]);
                    mTab.setValue("QtyEntered", result["QtyEntered"]);
                    mTab.setValue("MovementQty", result["MovementQty"]);
                }
                else {
                    mTab.setValue("M_Product_ID", null);
                    mTab.setValue("Line", null);
                    mTab.setValue("C_Charge_ID", null);
                    mTab.setValue("M_AttributeSetInstance_ID", null);
                    mTab.setValue("C_UOM_ID", null);
                    mTab.setValue("QtyEntered", null);
                    mTab.setValue("MovementQty", null);
                }
            }
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    /**
*  Callout function
*  path : VA143.Model.VA143CalloutJobWorkInOut.bpartner
*/
    VA143CalloutJobWorkInOut.prototype.bpartner = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            mTab.setValue("C_BPartner_Location_ID", null);
            mTab.setValue("AD_User_ID", null);
            return "";
        }
        this.setCalloutActive(true);
        try {
            if (mTab.getValue("C_BPartner_ID") != null) {
                var result = VIS.dataContext.getJSONRecord("VA143JobWorkInOut/GetFromBPartner", value.toString());
                if (result != null) {
                    mTab.setValue("C_BPartner_Location_ID", result["C_BPartner_Location_ID"]);
                    mTab.setValue("AD_User_ID", result["AD_User_ID"]);
                }
                else {
                    mTab.setValue("C_BPartner_Location_ID", null);
                    mTab.setValue("AD_User_ID", null);
                }
            }
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    /**
*  Callout function
*  path : VA143.Model.VA143CalloutJobWorkInOut.Qty
*/
    VA143CalloutJobWorkInOut.prototype.Qty = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //  
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var M_Product_ID = ctx.getContextAsInt(windowNo, "M_Product_ID");
            this.log.log(Level.WARNING, "qty - init - M_Product_ID=" + M_Product_ID);
            var movementQty, qtyEntered;
            var paramString = "";
            var precision = 0;

            //	No Product
            if (M_Product_ID == 0) {
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("QtyEntered"));
                mTab.setValue("MovementQty", qtyEntered);
            }
            //	UOM Changed - convert from Entered -> Product
            else if (mField.getColumnName().toString().equals("C_UOM_ID")) {
                var C_UOM_To_ID = value;
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("QtyEntered"));
                paramString = C_UOM_To_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MUOM/GetPrecision", paramString);
                var QtyEntered1 = Util.getValueOfDecimal(qtyEntered.toFixed(precision));
                if (qtyEntered.compareTo(QtyEntered1) != 0) {
                    this.log.fine("Corrected qtyEntered Scale UOM=" + C_UOM_To_ID
                        + "; qtyEntered=" + qtyEntered + "->" + QtyEntered1);
                    qtyEntered = QtyEntered1;
                    mTab.setValue("QtyEntered", qtyEntered);
                }

                paramString = M_Product_ID.toString().concat(",", C_UOM_To_ID.toString(),
                    ",", qtyEntered.toString());
                movementQty = VIS.dataContext.getJSONRecord("MUOMConversion/ConvertProductFrom", paramString);
                if (movementQty == null) {
                    movementQty = qtyEntered;
                }
                var conversion = qtyEntered.compareTo(movementQty) != 0;
                this.log.fine("UOM=" + C_UOM_To_ID
                    + ", qtyEntered=" + qtyEntered
                    + " -> " + conversion
                    + " movementQty=" + movementQty);
                ctx.setContext(windowNo, "UOMConversion", conversion ? "Y" : "N");
                mTab.setValue("MovementQty", movementQty);
            }
            else if (ctx.getContextAsInt(windowNo, "C_UOM_ID") == 0) {
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("QtyEntered"));
                mTab.setValue("MovementQty", qtyEntered);
            }
            else if (mField.getColumnName().toString().equals("QtyEntered")) {

                var C_UOM_To_ID = ctx.getContextAsInt(windowNo, "C_UOM_ID");
                qtyEntered = Util.getValueOfDecimal(value);
                paramString = M_Product_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MProduct/GetUOMPrecision", paramString);

                var QtyEntered1 = Util.getValueOfDecimal(qtyEntered.toFixed(precision));
                if (qtyEntered.compareTo(QtyEntered1) != 0) {
                    this.log.fine("Corrected qtyEntered Scale UOM=" + C_UOM_To_ID
                        + "; qtyEntered=" + qtyEntered + "->" + QtyEntered1);
                    qtyEntered = QtyEntered1;
                    mTab.setValue("QtyEntered", qtyEntered);
                }

                paramString = M_Product_ID.toString().concat(",", C_UOM_To_ID.toString(),
                    ",", qtyEntered.toString());
                movementQty = VIS.dataContext.getJSONRecord("MUOMConversion/ConvertProductFrom", paramString);

                if (movementQty == null) {
                    movementQty = qtyEntered;
                }
                var conversion = qtyEntered.compareTo(movementQty) != 0;
                this.log.fine("UOM=" + C_UOM_To_ID
                    + ", qtyEntered=" + qtyEntered
                    + " -> " + conversion
                    + " movementQty=" + movementQty);
                ctx.setContext(windowNo, "UOMConversion", conversion ? "Y" : "N");
                mTab.setValue("MovementQty", movementQty);
            }

            else if (mField.getColumnName().toString().equals("MovementQty")) {
                var C_UOM_To_ID = ctx.getContextAsInt(windowNo, "C_UOM_ID");
                movementQty = Util.getValueOfDecimal(value);

                paramString = M_Product_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MProduct/GetUOMPrecision", paramString);

                var MovementQty1 = Util.getValueOfDecimal(movementQty.toFixed(precision));
                if (movementQty.compareTo(MovementQty1) != 0) {
                    this.log.fine("Corrected movementQty "
                        + movementQty + "->" + MovementQty1);
                    movementQty = MovementQty1;
                    mTab.setValue("MovementQty", movementQty);
                }

                paramString = M_Product_ID.toString().concat(",", C_UOM_To_ID.toString(),
                    ",", movementQty.toString());
                qtyEntered = VIS.dataContext.getJSONRecord("MUOMConversion/ConvertProductTo", paramString);

        
                if (qtyEntered == null) {
                    qtyEntered = movementQty;
                }
                var conversion = movementQty.compareTo(qtyEntered) != 0;
                this.log.fine("UOM=" + C_UOM_To_ID
                    + ", movementQty=" + movementQty
                    + " -> " + conversion
                    + " qtyEntered=" + qtyEntered);
                ctx.setContext(windowNo, "UOMConversion", conversion ? "Y" : "N");
                mTab.setValue("QtyEntered", qtyEntered);
            }
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };


    VA143.Model = VA143.Model || {};
    VA143.Model.VA143CalloutJobWorkInOut = VA143CalloutJobWorkInOut; //assign object in Model NameSpace

    /* Sample END */
})(VA143, jQuery);
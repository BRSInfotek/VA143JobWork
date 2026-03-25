; VA143 = window.VA143 || {};

; (function (VA143, $) {

    var Level = VIS.Logging.Level;
    var Util = VIS.Utility.Util;

    function VA143CalloutJobWorkOrder() {
        VIS.CalloutEngine.call(this, "VA143.VA143CalloutJobWorkOrder");
    };

    VIS.Utility.inheritPrototype(VA143CalloutJobWorkOrder, VIS.CalloutEngine);

    VA143CalloutJobWorkOrder.prototype.convertQuantity = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //if (value == null) return "";

        //var uom = Util.getValueOfInt(mTab.getValue("C_UOM_ID"));
        //var product = Util.getValueOfInt(mTab.getValue("M_Product_ID"));
        //var qty = Util.getValueOfDecimal(mTab.getValue("QtyEntered"));
        //var lineID = Util.getValueOfInt(mTab.getValue("C_JobOrderLine_ID"));

        //if (product == 0 || qty == null) return "";

        //var convertedQty = qty; // conversion handled server-side if needed
        //mTab.setValue("VA143_QtyConverted", convertedQty);

        //if (lineID > 0) {
        //    VIS.dataContext.getJSONRecord(
        //        "VA143JobWorkOrder/UpdateComponentQty",
        //        lineID + "," + convertedQty
        //    );
        //}
        //return "";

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
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("Qty"));
                mTab.setValue("VA143_QtyConverted", qtyEntered);
            }
            //	UOM Changed - convert from Entered -> Product
            else if (mField.getColumnName().toString().equals("C_UOM_ID")) {
                var C_UOM_To_ID = value;
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("Qty"));
                paramString = C_UOM_To_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MUOM/GetPrecision", paramString);
                var QtyEntered1 = Util.getValueOfDecimal(qtyEntered.toFixed(precision));
                if (qtyEntered.compareTo(QtyEntered1) != 0) {
                    this.log.fine("Corrected qtyEntered Scale UOM=" + C_UOM_To_ID
                        + "; qtyEntered=" + qtyEntered + "->" + QtyEntered1);
                    qtyEntered = QtyEntered1;
                    mTab.setValue("Qty", qtyEntered);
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
                mTab.setValue("VA143_QtyConverted", movementQty);
            }
            else if (ctx.getContextAsInt(windowNo, "C_UOM_ID") == 0) {
                qtyEntered = Util.getValueOfDecimal(mTab.getValue("Qty"));
                mTab.setValue("VA143_QtyConverted", qtyEntered);
            }
            else if (mField.getColumnName().toString().equals("Qty")) {

                var C_UOM_To_ID = ctx.getContextAsInt(windowNo, "C_UOM_ID");
                qtyEntered = Util.getValueOfDecimal(value);
                paramString = M_Product_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MProduct/GetUOMPrecision", paramString);

                var QtyEntered1 = Util.getValueOfDecimal(qtyEntered.toFixed(precision));
                if (qtyEntered.compareTo(QtyEntered1) != 0) {
                    this.log.fine("Corrected qtyEntered Scale UOM=" + C_UOM_To_ID
                        + "; qtyEntered=" + qtyEntered + "->" + QtyEntered1);
                    qtyEntered = QtyEntered1;
                    mTab.setValue("Qty", qtyEntered);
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
                mTab.setValue("VA143_QtyConverted", movementQty);
            }

            else if (mField.getColumnName().toString().equals("VA143_QtyConverted")) {
                var C_UOM_To_ID = ctx.getContextAsInt(windowNo, "C_UOM_ID");
                movementQty = Util.getValueOfDecimal(value);

                paramString = M_Product_ID.toString();
                precision = VIS.dataContext.getJSONRecord("MProduct/GetUOMPrecision", paramString);

                var MovementQty1 = Util.getValueOfDecimal(movementQty.toFixed(precision));
                if (movementQty.compareTo(MovementQty1) != 0) {
                    this.log.fine("Corrected movementQty "
                        + movementQty + "->" + MovementQty1);
                    movementQty = MovementQty1;
                    mTab.setValue("VA143_QtyConverted", movementQty);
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
                mTab.setValue("Qty", qtyEntered);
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

    VA143CalloutJobWorkOrder.prototype.quantity = function (ctx, windowNo, mTab, mField, value, oldValue) {
        return this.convertQuantity(ctx, windowNo, mTab, mField, value, oldValue);
    };

    // VA143.Model.VA143CalloutJobWorkOrder.setFromJobWorkRequisition
    VA143CalloutJobWorkOrder.prototype.setFromJobWorkRequisition = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //if (value == null) return "";
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
                var RequisitionID = Util.getValueOfInt(mTab.getValue("VA143_JobWorkRequisition_ID"));
                if (RequisitionID == 0) return "";

                var data = VIS.dataContext.getJSONRecord("VA143JobWorkOrder/GetJobWorkRequisition", RequisitionID);

                if (data != null) {
                    // mTab.setValue("C_BPartner_ID", data["C_BPartner_ID"]);
                    // mTab.setValue("C_BPartner_Location_ID", data["C_BPartner_Location_ID"]);
                    mTab.setValue("AD_User_ID", data["AD_User_ID"]);
                    mTab.setValue("M_Warehouse_ID", data["M_Warehouse_ID"]);
                    mTab.setValue("VA143_PriorityRule", data["PriorityRule"]);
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
    // VA143.Model.VA143CalloutJobWorkOrder.setFromJobWorkRequisitionLine
    VA143CalloutJobWorkOrder.prototype.setFromJobWorkRequisitionLine = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //if (value == null) return "";

        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var lineID = Util.getValueOfInt(mTab.getValue("VA143_JobWorkRequisitionLine_ID"));
            if (lineID == 0) return "";

            var data = VIS.dataContext.getJSONRecord("VA143JobWorkOrder/GetJobWorkRequisitionLine", lineID);

            if (data != null) {
                if (data["M_Product_ID"] > 0)
                    mTab.setValue("M_Product_ID", data["M_Product_ID"]);
                //else if (data["C_Charge_ID"] > 0) {
                mTab.setValue("C_Charge_ID", data["C_Charge_ID"]);
                mTab.setValue("PriceEntered", data["PriceEntered"]);
                //     mTab.setValue("M_Product_ID", null);
                // }
                mTab.setValue("M_AttributeSetInstance_ID", data["M_AttributeSetInstance_ID"]);
                mTab.setValue("C_UOM_ID", data["C_UOM_ID"]);
                mTab.setValue("Qty", data["Qty"]);
                mTab.setValue("VA143_QtyConverted", data["VA143_QtyConverted"]);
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

    VA143CalloutJobWorkOrder.prototype.setFromDocumentType = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //if (value == null) return "";
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var docTypeID = Util.getValueOfInt(mTab.getValue("C_DocType_ID"));
            if (docTypeID == 0) return "";

            var data = VIS.dataContext.getJSONRecord("VA143JobWorkOrder/GetDocumentType", docTypeID);
            if (data != null)
                mTab.setValue("IsJobWork", data["IsJobWork"]);
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    VA143CalloutJobWorkOrder.prototype.calculateAmounts = function (ctx, windowNo, mTab, mField, value, oldValue) {
        //if (value == null) return "";
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var qty = Util.getValueOfDecimal(mTab.getValue("Qty")) || 0;
            var convertedQty = Util.getValueOfDecimal(mTab.getValue("VA143_QtyConverted")) || 0;
            var unitPrice = Util.getValueOfDecimal(mTab.getValue("Price")) || 0;

            var price = (unitPrice / (convertedQty / qty));
            /* mTab.setValue("Price", price);*/
            mTab.setValue("PriceEntered", price);

            /* var lineAmt = qty * price;*/
            var lineAmt = convertedQty * price;
            mTab.setValue("LineNetAmt", lineAmt);

            var taxID = Util.getValueOfInt(mTab.getValue("C_Tax_ID"));
            var taxAmt = 0;

            if (taxID > 0) {
                var tax = VIS.dataContext.getJSONRecord("VA143JobWorkOrder/GetTaxRate", taxID);
                var rate = tax != null ? tax["Rate"] : 0;
                taxAmt = (lineAmt * rate) / 100;
                mTab.setValue("TaxAmt", taxAmt);
            }
            mTab.setValue("VA143_TotalLineNetAmt", lineAmt + taxAmt);
        }
        catch (err) {
            this.setCalloutActive(false);
            this.log.severe(err.toString());
        }
        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    VA143CalloutJobWorkOrder.prototype.calculateTaxAndTotal = function (ctx, windowNo, mTab, mField, value, oldValue) {
        return this.calculateAmounts(ctx, windowNo, mTab, mField, value, oldValue);
    };

    VA143CalloutJobWorkOrder.prototype.updateTaxBasedOnCharge = function (ctx, windowNo, mTab, mField, value, oldValue) {
        var chargeID = Util.getValueOfInt(mTab.getValue("C_Charge_ID"));
        
        if (this.isCalloutActive() || chargeID <= 0) {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var data = VIS.dataContext.getJSONRecord("VA143JobWorkOrder/GetChargeTax", chargeID);
            if (data != null)
                mTab.setValue("C_Tax_ID", data["C_Tax_ID"]);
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
    VA143.Model.VA143CalloutJobWorkOrder = VA143CalloutJobWorkOrder;

})(VA143, jQuery);

; VA143 = window.VA143 || {};

; (function (VA143, $) {

    var Util = VIS.Utility.Util;

    function VA143CalloutJobWorkRequisition() {
        VIS.CalloutEngine.call(this, "VA143.VA143CalloutJobWorkRequisition");
    };

    VIS.Utility.inheritPrototype(VA143CalloutJobWorkRequisition, VIS.CalloutEngine);

    /**
     * validateBOMFormula
     * Table: VA143_JobWorkRequisition
     * VA143.Model.VA143CalloutJobWorkRequisition.validateBOMFormula
     */
    VA143CalloutJobWorkRequisition.prototype.validateBOMFormula = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (value == null)
            return "";

        // Get VA143_JobWorkRequisition_ID from line
        var requisitionID = Util.getValueOfInt(mTab.getValue("VA143_JobWorkRequisition_ID"));
        if (requisitionID == null || requisitionID == 0)
            return "";

        // Fetch JobOrderType from header
        var jobOrderType = VIS.dataContext.getJSONRecord(
            "VA143JobWorkRequisition/GetJobOrderType",
            requisitionID
        );

        if (jobOrderType != null && jobOrderType["VA143_JobOrderType"] === "PV") {
            mTab.setValue("PP_Product_BOM_ID", null);
            return "BOM Formula cannot be selected when JobOrderType is 'Component Provided by Vendor'.";
        }

        return "";
    };

    /**
   * setFromProduct
   * Table: VA143_JobWorkRequisition
   * VA143.Model.VA143CalloutJobWorkRequisition.setFromProduct
   */
    VA143CalloutJobWorkRequisition.prototype.setFromProduct = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null) {
            mTab.setValue("M_BOM_ID", null);
            mTab.setValue("C_UOM_ID", null);
            return "";
        }
        this.setCalloutActive(true);
        if (mTab.getValue("M_Product_ID") != null) {
            var result = VIS.dataContext.getJSONRecord("VA143JobWorkRequisition/GetFromProduct", value.toString());
            if (result != null) {
                mTab.setValue("M_BOM_ID", result["M_BOM_ID"]);
                mTab.setValue("C_UOM_ID", result["C_UOM_ID"]);
            }
            else {
                mTab.setValue("M_BOM_ID", null);
                mTab.setValue("C_UOM_ID", null);
            }
        }

        this.setCalloutActive(false);
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    /**
     * calculateAmounts
     * Path : VA143.Model.VA143CalloutJobWorkRequisition.calculateAmounts
     */
    VA143CalloutJobWorkRequisition.prototype.calculateAmounts = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (value == null)
            return "";

        var qty = Util.getValueOfDecimal(mTab.getValue("Qty")); 
        var convertedQty = Util.getValueOfDecimal(mTab.getValue("VA143_QtyConverted"));
        var unitprice = Util.getValueOfDecimal(mTab.getValue("UnitPrice")); 

        if (qty == null) qty = 0;
        if (price == null) price = 0;
        if (convertedQty == null) convertedQty = 0;

        var uom = Util.getValueOfInt(mTab.getValue("C_UOM_ID"));
        var scale = 2;

        if (uom > 0) {
            var precision = VIS.dataContext.getJSONRecord(
                "VA143JobWorkRequisition/GetUOMPrecision",
                uom
            );
            if (precision != null)
                scale = Util.getValueOfInt(precision["Precision"]);
        }

        var price = (unitprice / (convertedQty / qty));
        /*mTab.setValue("UnitPrice", price);*/
        mTab.setValue("PriceEntered", price);

        var lineAmount = (convertedQty * price);
        lineAmount = VIS.Utility.Util.getValueOfDecimal(lineAmount.toFixed(scale));

        mTab.setValue("LineNetAmt", lineAmount);
        return "";
    };

    VA143.Model = VA143.Model || {};
    VA143.Model.VA143CalloutJobWorkRequisition = VA143CalloutJobWorkRequisition;

})(VA143, jQuery);

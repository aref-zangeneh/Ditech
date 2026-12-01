/*
** nopCommerce ctateProvince select js functions
*/
+function ($) {
    'use strict';
    if ('undefined' == typeof (jQuery)) {
        throw new Error('jQuery JS required');
    }
    function ctateProvinceSelectHandler() {
        var $this = $(this);
        var selectedItem = $this.val();
        var city = $($this.data('city'));
        var loading = $($this.data('loading'));
        loading.show();
        $.ajax({
            cache: false,
            type: "GET",
            url: $this.data('url'),
            data: { 
              'ctateProvinceId': selectedItem,
              'addSelectStateItem': "true" 
            },
            success: function (data, textStatus, jqXHR) {
                city.html('');
                $.each(data,
                    function (id, option) {
                        city.append($('<option></option>').val(option.id).html(option.name));
                    });
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert('Failed to retrieve states.');
            },
            complete: function(jqXHR, textStatus) {
              var stateId = (typeof Billing !== "undefined") ? Billing.selectedStateId : (typeof CheckoutBilling !== "undefined") ? CheckoutBilling.selectedStateId : 0;
              $('#' + city[0].id + ' option[value=' + stateId + ']').prop('selected', true);

              loading.hide();
            }
        });
    }
    if ($(document).has('[data-trigger="ctateProvince-select"]')) {
        $('select[data-trigger="ctateProvince-select"]').change(ctateProvinceSelectHandler);
    }
    $.fn.ctateProvinceSelect = function () {
        this.each(function () {
            $(this).change(ctateProvinceSelectHandler);
        });
    }
}(jQuery); 
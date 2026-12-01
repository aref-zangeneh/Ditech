var CheckoutBilling = {
  form: false,
  selectedStateId: 0,

  init: function (form) {
    this.form = form;
  },

  editAddress: function (url, addressId) {
    //CheckoutBilling.resetBillingForm();

    var prefix = 'BillingNewAddress_';
    $.ajax({
      cache: false,
      type: "GET",
      url: url,
      data: {
        "addressId": addressId
      },
      success: function (data, textStatus, jqXHR) {
        $.each(data,
          function (id, value) {
            //console.log("id:" + id + "\nvalue:" + value);
            if (value !== null) {
              var val = $(`#${prefix}${id}`).val(value);
              if (id.indexOf('StateProvinceId') >= 0) {
                val.trigger('change');
              }
              if (id.indexOf('CityId') >= 0) {
                CheckoutBilling.setSelectedStateId(value);
              }
            }
          });
      },
      complete: function (jqXHR, textStatus) {
        $('#toggle-billing-address').hide();
        $('#billingaddress-next-button').hide();
        $('#billingaddress-save-button').show();
        $('#billingaddress-cancel-button').show();
        $('#billingaddress-new-form .title-text').html('Edit address');
      },
      error: function (err) {
        alert(err);
      }
    });
  },

  NextStep: function (url) {
    $.ajax({
      url: url,
      cache: false,
      success: function (data) {

      },
      error: function (error) {
        alert(error);
      }
    });
  },

  saveEditAddress: function (url) {
    //$.ajax({
    //  cache: false,
    //  url: url,
    //  data: $(this.form).serialize(),
    //  type: "POST",
    //  success: function (response) {
    //    location.href = response.redirect;
    //    return true;
    //  },
    //  error: function (err) {
    //    alert(err);
    //  }
    //});
    //var url = '@(storeLocation)checkout/SaveEditAddress/';
    var Id = $('#BillingNewAddress_Id').val();
    var FirstName = $('#BillingNewAddress_FirstName').val();
    var LastName = $('#BillingNewAddress_LastName').val();
    var Email = $('#BillingNewAddress_Email').val();
    var Company = $('#BillingNewAddress_Company').val();
    var StateProvinceId = $('#BillingNewAddress_StateProvinceId').val();
    var CityId = $('#BillingNewAddress_CityId').val();
    var County = $('#BillingNewAddress_County').val();
    var City = $('#BillingNewAddress_City').val();
    var Address1 = $('#BillingNewAddress_Address1').val();
    var Address2 = $('#BillingNewAddress_Address2').val();
    var ZipPostalCode = $('#BillingNewAddress_ZipPostalCode').val();
    var PhoneNumber = $('#BillingNewAddress_PhoneNumber').val();
    var FaxNumber = $('#BillingNewAddress_FaxNumber').val();
    $.ajax({
      cache: false,
      url: url,
      data: {
        model: {
          BillingNewAddress: {
            Id: Id,
            FirstName: FirstName,
            LastName: LastName,
            Email: Email,
            Company: Company,
            StateProvinceId: StateProvinceId,
            CityId: CityId,
            County: County,
            City: City,
            Address1: Address1,
            Address2: Address2,
            ZipPostalCode: ZipPostalCode,
            PhoneNumber: PhoneNumber,
            FaxNumber: FaxNumber
          }
        }
      },
      type: "POST",
      success: function (response) {
        //alert(document.querySelector('.address-grid').id);
        $('#address_grid').html(response);
        reloadShippingAddress(url);
        //reloadShippingAddress(url);
        //return true;
      },
      error: function (err) {
        alert(err);
      }
    });
  },

  shippingNewAddress: function (url) {
    //alert('EhsanNozari');
    var Id = $('#ShippingNewAddress_Id').val();
    var FirstName = $('#ShippingNewAddress_FirstName').val();
    var LastName = $('#ShippingNewAddress_LastName').val();
    var Email = $('#ShippingNewAddress_Email').val();
    var Company = $('#ShippingNewAddress_Company').val();
    var StateProvinceId = $('#ShippingNewAddress_StateProvinceId').val();
    var CityId = $('#ShippingNewAddress_CityId').val();
    var County = $('#ShippingNewAddress_County').val();
    var City = $('#ShippingNewAddress_City').val();
    var Address1 = $('#ShippingNewAddress_Address1').val();
    var Address2 = $('#ShippingNewAddress_Address2').val();
    var ZipPostalCode = $('#ShippingNewAddress_ZipPostalCode').val();
    var PhoneNumber = $('#ShippingNewAddress_PhoneNumber').val();
    var FaxNumber = $('#ShippingNewAddress_FaxNumber').val();
    $.ajax({
      cache: false,
      url: url,
      data: {
        model: {
          ShippingNewAddress: {
            Id: Id,
            FirstName: FirstName,
            LastName: LastName,
            Email: Email,
            Company: Company,
            StateProvinceId: StateProvinceId,
            CityId: CityId,
            County: County,
            City: City,
            Address1: Address1,
            Address2: Address2,
            ZipPostalCode: ZipPostalCode,
            PhoneNumber: PhoneNumber,
            FaxNumber: FaxNumber
          }
        }
      },
      type: "POST",
      success: function (response) {
        $('#address_grid_Shipping').html(response);
        //$('#address_grid').html(response);
        reloadBillingAddress(url);
        //return true;
      },
      error: function (err) {
        alert(err);
      }
    });
  },

  deleteEditAddress: function (url, addressId) {
    displayAjaxLoading(true);
    $.ajax({
      cache: false,
      type: "GET",
      url: url,
      data: {
        "addressId": addressId
      },
      success: function (response) {
        displayAjaxLoading(false);
        location.href = response.redirect;
        return true;
      },
      error: function (err) {
        displayAjaxLoading(false);
        alert(err);
      }
    });
  },

  resetBillingForm: function () {
    $(':input', '#billingaddress-new-form')
      .not(':button, :submit, :reset, :hidden').removeAttr('checked').removeAttr('selected')
      .not(':checkbox, :radio, select').val('');

    $('select option[value="0"]').prop('selected', true);
  },

  setSelectedStateId: function (id) {
    this.selectedStateId = id;
  },

  reloadBillingAddress: function (url) {
    reloadBillingAddress(url);
  },

  reloadShippingAddress: function (url) {
    reloadShippingAddress(url);
  }
}

function reloadShippingAddress(url) {
  url = url.replace("SaveEditAddress", "ShippingNewAddress");
  $.ajax({
    cache: false,
    url: url,
    type: "GET",
    success: function (response) {
      $('#address_grid_Shipping').html(response);
    },
    error: function (err) {
      alert(err);
    }
  });
}

function reloadBillingAddress(url) {
  url = url.replace("NewShippingAddress", "BillingNewAddress");
  $.ajax({
    cache: false,
    url: url,
    type: "GET",
    success: function (response) {
      $('#address_grid').html(response);
    },
    error: function (err) {
      alert(err);
    }
  });
}
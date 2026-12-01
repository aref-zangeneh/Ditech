var CatalogProducts = {
  settings: {
    ajax: false,
    fetchUrl: false,
    browserPath: false,
  },

  params: {
    jqXHR: false,
  },

  init: function (settings) {
    this.settings = $.extend({}, this.settings, settings);
  },

  getProducts: function (pageNumber) {
    if (this.params.jqXHR && this.params.jqXHR.readyState !== 4) {
      this.params.jqXHR.abort();
    }

    var urlBuilder = createProductsURLBuilder(this.settings.browserPath);

    if (pageNumber) {
      urlBuilder.addParameter('pagenumber', pageNumber);
    }

    var beforePayload = {
      urlBuilder
    };
    $(this).trigger({ type: "before", payload: beforePayload });

    this.setBrowserHistory(urlBuilder.build());

    if (!this.settings.ajax) {
      setLocation(urlBuilder.build());
    } else {
      this.setLoadWaiting(1);

      var self = this;
      this.params.jqXHR = $.ajax({
        cache: false,
        url: urlBuilder.addBaseUrl(this.settings.fetchUrl).build(),
        type: 'GET',
        success: function (response) {
          $('.products-wrapper').html(response);
          $(self).trigger({ type: "loaded" });
        },
        error: function () {
          $(self).trigger({ type: "error" });
        },
        complete: function () {
          self.setLoadWaiting();
        }
      });
    }
  },

  setLoadWaiting(enable) {
    var $busyEl = $('.ajax-products-busy');
    if (enable) {
      $busyEl.show();
    } else {
      document.getElementsByClassName('products-wrapper')[0].scrollIntoView()
      $busyEl.hide();
    }
  },

  setBrowserHistory(url) {
    window.history.replaceState({ path: url }, '', url);
  }
}
var ProductReviewOverview = {
  settings: {
    ajax: false,
    fetchUrl: false,
    browserPath: false,
  },

  params: {
    jqXHR: false,
  },

  init: function (settings) {
    this.settings = $.extend({}, this.settings, settings);
  },

  getComments: function (pageNumber,productId) {
    if (this.params.jqXHR && this.params.jqXHR.readyState !== 4) {
      this.params.jqXHR.abort();
    }

    var urlBuilder = createCommentsURLBuilder();

    if (pageNumber) {
      urlBuilder.addParameter('pagenumber', pageNumber);
    }

    var beforePayload = {
      urlBuilder
    };
    var skip = $('#product-reviewList').attr('data-page')
    $(this).trigger({ type: "before", payload: beforePayload });
    this.setLoadWaiting(1);
      var self = this;
      this.params.jqXHR = $.ajax({
        cache: false,
        url: `/api/ProductReview/GetReview/productId=${productId}&take=15&skip=${skip}`,
        type: 'GET',
        success: function (response) {
          $('.loading-box').html(response);
          $(self).trigger({ type: "loaded" });
        },
        error: function () {
          $(self).trigger({ type: "error" });
        },
        complete: function () {
          self.setLoadWaiting();
        }
      });
  },

  setLoadWaiting(enable) {
    var $busyEl = $('.ajax-products-busy');
    if (enable) {
      $busyEl.show();
    } else {
      $busyEl.hide();
    }
  },

  setBrowserHistory(url) {
    window.history.replaceState({ path: url }, '', url);
  }
}
let getProductReviews = async (productId, take, page) => {
  var _url = `/ProductReviews/${productId}?take=${take}&skip=${page}`
  var settings = {
    "url": _url,
    "method": "GET",
  };
  return $.ajax(settings).done(function (response) {
    return response;
  });
}

let createProductReviews = (ProductId, ReviewText, Rating = 0, Title = '') => {
  //var _url = `/api/ProductReview/CreateReview`
  var _url = `/ProductReview/CreateReview`
  var settings = {
    "url": _url,
    "method": "POST",
    "headers": {
      "Content-Type": "application/json"
    },
    "data": JSON.stringify({
      "Title": Title,
      "ReviewText": ReviewText,
      "ProductId": ProductId,
      "Rating": Rating
    }),
  };
  return $.ajax(settings).done(function (response) {
    if (response == 1) {
      displayBarNotification('نظر شما ثبت شده و منتظر تایید است', 'success', 2000);
    } else {
      displayBarNotification('نظر شما ثبت نشد، مجدد تلاش کنید', 'warning', 2000);
    }
    return response;
  });
}

function createProductsURLBuilder(baseUrl) {
  return {
    params: {
      baseUrl: baseUrl,
      query: {}
    },

    addBaseUrl: function (url) {
      this.params.baseUrl = url;
      return this;
    },

    addParameter: function (name, value) {
      this.params.query[name] = value;
      return this;
    },

    build: function () {
      var query = $.param(this.params.query);
      var url = this.params.baseUrl;

      return url.indexOf('?') !== -1
        ? url + '&' + query
        : url + '?' + query;
    }
  }
}

function createCommentsURLBuilder() {
  var currentPage = $("#product-reviewList").attr("data-page");
  if (currentPage == "") {
    $("#product-reviewList").attr("data-page", 0);
    return 0;
  } else {
    currentPage = currentPage + 1;
    $("#product-reviewList").attr("data-page", currentPage);
    currentPage;
  }
}
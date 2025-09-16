var ClsItems = {
    GetAll: function () {
        Helper.AjaxCallGet("https://localhost:7128/api/Items", {}, "json",
            function (data) {


                $('#ItemPagination').pagination({
                    dataSource: data.data || data, // handle both cases
                    pageSize: 15,
                    showGoInput: true,
                    showGoButton: true,
                    callback: function (data, pagination) {
                        var htmlData = "";

                        for (var i = 0; i < data.length; i++) {
                            htmlData += ClsItems.DrawItem(data[i]);
                        }

                        var d1 = document.getElementById('ItemArea');
                        if (d1) {
                            d1.innerHTML = htmlData;
                        }
                    }
                });
            }, function () { });
    },
    DrawItem: function (item) {
        const baseUrl = '/Uploads/Items/'; // set from Razor if needed
        return `
            <div class="product-box col-xl-2 col-lg-3 col-sm-4 col-6" >

            <div class="img-wrapper">
                <div class="front">
                    <a href="/Item/Details/${item.id}">
                        <img  src="${baseUrl}${item.imageName}"
                             class="img-fluid blur-up lazyload bg-img"
                             alt="${item.itemName}">
                    </a>
                </div>
                <div class="cart-info cart-wrap">
                    <a href="/Wishlist/Add/${item.id}" title="Add to Wishlist">
                        <i class="ti-heart" aria-hidden="true"></i>
                    </a>
                    <a href="#" data-toggle="modal" data-target="#quick-view" title="Quick View">
                        <i class="ti-search" aria-hidden="true"></i>
                    </a>
                    <a href="/Compare/Add/${item.id}" title="Compare">
                        <i class="ti-reload" aria-hidden="true"></i>
                    </a>
                </div>
                <a href="/Order/AddToCart?itemId=${item.id}" class="add-button">
                    add to cart
                </a>
            </div>
            <div class="product-detail">
                <div class="rating">
                    <i class="fa fa-star"></i><i class="fa fa-star"></i>
                    <i class="fa fa-star"></i><i class="fa fa-star"></i>
                    <i class="fa fa-star"></i>
                </div>
                <a href="/Item/Details/${item.id}">
                    <h6>${item.itemName}</h6>
                </a>
                <h4>${item.salesPrice}</h4>
            </div>
            </div>
    `;
    }


}

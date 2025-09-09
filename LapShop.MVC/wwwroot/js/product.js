function DeleteItem(url) {
    alert(url)
    Swal.fire({

        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "POST",
                headers: {
                    "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
                },
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);

                        // If you're using DataTables
                        if (typeof dataTable !== "undefined") {
                            dataTable.ajax.reload();
                        } else {
                            // fallback: reload page
                            location.reload();
                        }

                        Swal.fire({
                            title: "Deleted!",
                            text: "Your item has been deleted.",
                            icon: "success"
                        });
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function () {
                    toastr.error("Something went wrong!");
                }
            });
        }
    });
}

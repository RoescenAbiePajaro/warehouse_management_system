
    var Toast = Swal.mixin({
        toast: true,
        position: 'top-end',
        showConfirmButton: false,
        timer: 3000
    });

    function alertSwal(icon,title)
    {
        Toast.fire({
            icon: icon,
            title: title
        });
    }


$(document).ready(function () {
    alert("ok")
    $('#countrySelect').change(function () {
        debugger
        var countryId = $(this).val();
        if (countryId) {
            $.ajax({
                url: '/YourController/GetStates', // Change the URL to your controller action
                type: 'GET',
                data: { countryId: countryId },
                success: function (data) {
                    $('#stateSelect').html(data);
                    $('#stateSelect').prop('disabled', false);
                }
            });
        } else {
            $('#stateSelect').html('<option value="">Select State</option>');
            $('#stateSelect').prop('disabled', true);
        }
    });

    $('#stateSelect').change(function () {
        var stateId = $(this).val();
        if (stateId) {
            $.ajax({
                url: '/YourController/GetCities', // Change the URL to your controller action
                type: 'GET',
                data: { stateId: stateId },
                success: function (data) {
                    $('#citySelect').html(data);
                    $('#citySelect').prop('disabled', false);
                }
            });
        } else {
            $('#citySelect').html('<option value="">Select City</option>');
            $('#citySelect').prop('disabled', true);
        }
    });
});

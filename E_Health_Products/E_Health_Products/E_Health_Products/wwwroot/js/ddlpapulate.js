$(document).ready(function () {
    
    
    // Populate countries dropdown
    $.get("/Employee/Country", function (data) {
       
        
        var countryDropdown = $("#countryDropdown");
        countryDropdown.empty();
        countryDropdown.append($("<option>").val("").text("Select Country"));
        $.each(data, function (i, valuse) {
            countryDropdown.append($("<option>").val(valuse.countryId).text(valuse.countryName));
        });
    });

    // Handle change event for country dropdown
    $("#countryDropdown").change(function () {
       
        var countryId = $(this).val();

        if (countryId) {
            // Populate states dropdown based on selected country
            $.get("/Employee/State/" + countryId, function (data) {
                var stateDropdown = $("#stateDropdown");
                stateDropdown.empty();
                stateDropdown.append($("<option>").val("").text("Select State"));
                $.each(data, function (key, value) {
                    stateDropdown.append($("<option>").val(value.stateId).text(value.stateName));
                });
            });
        }
    });


    // Handle change event for state dropdown
    $("#stateDropdown").change(function () {
      
        var stateId = $(this).val();
        if (stateId) {
            // Populate cities dropdown based on selected state
            $.get("/Employee/city/" + stateId, function (data) {
                var cityDropdown = $("#cityDropdown");
                cityDropdown.empty();
                cityDropdown.append($("<option>").val("").text("Select City"));
                $.each(data, function (key, value) {
                    cityDropdown.append($("<option>").val(value.cityId).text(value.cityName));
                });
            });
        }
    });
});
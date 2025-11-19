var luciferAjaxUtil = {
    defaultParams: {
        'url': null,
        'type': "POST",
        'async': true,
        'cache': false,
        'contentType': 'application/json; charset=utf-8',
        'dataType': 'json',
        'data': {}
    },
    makeAjaxCall: function (url, type, dataToSend, successMethod) {
        $.ajax({
            url: url,
            type: type,
            contentType: this.defaultParams.contentType,
            data: JSON.stringify(dataToSend)
        }).done(function (data) {
            successMethod(data);
        });
    },   
};
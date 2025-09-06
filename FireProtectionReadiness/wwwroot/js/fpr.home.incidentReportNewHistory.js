function getGambarHistory(id) {
    var link = '/Home/GetFileIncidentReportNewHistory/' + id;
    document.getElementById("gambarHistory").src = link;
}

function getGambarCurrent(id) {
    var link = '/Home/GetFileIncidentReportNew/' + id;
    document.getElementById("gambarCurrent").src = link;
}

        
$(document).ready(function () {
    var Idpreview = $("#IdCurrent").text();
    getGambarCurrent(Idpreview);

    var IdHistory = $("#IdHistory").text();
    getGambarHistory(IdHistory);
});


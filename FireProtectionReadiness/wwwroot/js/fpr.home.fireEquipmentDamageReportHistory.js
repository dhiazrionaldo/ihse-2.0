function getGambarHistory(id) {
    var link = '/Home/GetFileDamageReportHistory/' + id;
    document.getElementById("gambarHistory").src = link;
}

function getGambarCurrent(id) {
    var link = '/Home/GetFileDamageReport/' + id;
    document.getElementById("gambarCurrent").src = link;
}

        
$(document).ready(function () {
    var Idpreview = $("#IdCurrent").text();
    getGambarCurrent(Idpreview);

    var IdHistory = $("#IdHistory").text();
    getGambarHistory(IdHistory);
});


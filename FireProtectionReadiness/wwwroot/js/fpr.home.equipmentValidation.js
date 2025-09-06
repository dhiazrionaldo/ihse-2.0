
var viewModel;

function ViewModel() {
    var urlPath = window.location.origin;

    function DataSum(categoryName, total) {
        var self = this;
        self.categoryName = ko.observable(categoryName);
        self.total = ko.observable(total);
    }

    function FireProcedureList(id, docNo, categoryName, fileName, contentType, fileSize, modifiedBy, modifiedDate) {
        var self = this;
        self.id = ko.observable(id);
        self.docNo = ko.observable(docNo);
        self.categoryName = ko.observable(categoryName);
        self.fileName = ko.observable(fileName);
        self.contentType = ko.observable(contentType);
        self.fileSize = ko.observable(fileSize);
        self.modifiedBy = ko.observable(modifiedBy);
        self.modifiedDate = ko.observable(modifiedDate);
    }

    function Category(id, categoryName, modifiedBy, modifiedDate) {
        var self = this;
        self.id = ko.observable(id);
        self.categoryName = ko.observable(categoryName);
        self.modifiedBy = ko.observable(modifiedBy);
        self.modifiedDate = ko.observable(modifiedDate);
    }


    var self = this;
    self.list = ko.observableArray([]);
    self.dataSum = ko.observableArray([]);
    self.dataCategory = ko.observableArray([]);

    self.selectedCategory = ko.observable();
    self.docNo = ko.observable();
    self.docName = ko.observable();

    self.getData = function () {
        $.ajax({
            url: urlPath + "/api/Report/GetDataActionReport/",
            type: "GET",
            async: false,
            success: function (data) {
                self.dataSum([]);
                self.dataSum(ko.utils.arrayMap(data.m_Item1, function (sum) {
                    return new DataSum(sum.CategoryName, sum.Total);
                }));

                self.list([]);
                self.list(ko.utils.arrayMap(data.m_Item2, function (l) {
                    return new FireProcedureList(l.Id, l.DocNo, l.CategoryName, l.FileName, l.ContentType, l.FileSize, l.ModifiedBy, l.ModifiedDate)
                }));

            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.getCategory = function () {
        $.ajax({
            url: urlPath + "/api/FireProcedure/GetCategoryFireProcedure/",
            type: "GET",
            success: function (data) {
                self.dataCategory(ko.utils.arrayMap(data, function (ctg) {
                    return new Category(ctg.Id, ctg.CategoryName, ctg.ModifiedBy, ctg.modifiedDate);
                }));

            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.uploadFile = function () {
        var fd = new FormData();
        if (!$("#postedFile")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFile")[0].files[0]);
        fd.append('DocNo', self.docNo());
        fd.append('DocName', self.docName());
        fd.append('CategoryId', self.selectedCategory().id());

        $.ajax({
            url: urlPath + "/api/Report/UploadActionReport/",
            data: fd,
            processData: false,
            contentType: false,
            type: 'POST',
            success: function (data) {
                alert(data);
                self.getData();
                $('#myModal').modal('hide');
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.getFile = function (data) {
        window.location = urlPath + "/Home/GetFileActionReport/" + data.id();
        //urlPath + "/Home/GetFileFireProcedure/" + data.id();
        //"https://docs.google.com/viewer?url=" + urlPath + "/Home/GetFileFireProcedure/" + data.id();
    }

    self.getData();
    self.getCategory();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('actionReport'));

$(document).ready(function () {
    $('#tableReport').DataTable({
        initComplete: function () {
            this.api().columns().every(function (i) {
                var column = this;
                var select = $('<select><option value=""></option></select>')
                    .appendTo($(column.header()).empty())
                    .on('change', function () {
                        var val = $.fn.dataTable.util.escapeRegex(
                            $(this).val()
                        );

                        column
                            .search(val ? '^' + val + '$' : '', true, false)
                            .draw();
                    });

                column.data().unique().sort().each(function (d, j) {
                    select.append('<option value="' + d + '">' + d + '</option>')
                });
            });
        },
        "ordering": false
    });
});
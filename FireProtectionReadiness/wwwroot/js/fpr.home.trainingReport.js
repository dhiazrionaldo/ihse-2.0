var viewModel;
var selectYear = $('#selectYear');
var filterCategory = $('#filterCategory');

ko.bindingHandlers['modal'] = {
	init: function (element, valueAccessor, allBindingsAccessor) {
		var allBindings = allBindingsAccessor();
		var $element = $(element);
		$element.addClass('hide modal');

		if (allBindings.modalOptions && allBindings.modalOptions.beforeClose) {
			$element.on('hide', function () {
				var value = ko.utils.unwrapObservable(valueAccessor());
				return allBindings.modalOptions.beforeClose(value);
			});
		}
	},
	update: function (element, valueAccessor) {
		var value = ko.utils.unwrapObservable(valueAccessor());
		if (value) {
			$(element).removeClass('hide').modal('show');
		} else {
			$(element).modal('hide');
		}
	}
};

ko.bindingHandlers.dateString = {
	update: function (element, valueAccessor, allBindingsAccessor, viewModel) {
		var value = valueAccessor(),
			allBindings = allBindingsAccessor();
		var valueUnwrapped = ko.utils.unwrapObservable(value);
		var pattern = allBindings.datePattern || 'mmmm d, yyyy';
		if (valueUnwrapped == undefined || valueUnwrapped == null) {
			$(element).text("");
		}
		else {
			var date = moment(valueUnwrapped, "YYYY-MM-DDTHH:mm:ss"); 
			$(element).text(moment(date).format(pattern));
		}
	}
};

function ViewModel() {
	var urlPath = window.location.origin;

	function DataSum(categoryName, total, color) {
		var self = this;
		self.categoryName = ko.observable(categoryName);
		self.total = ko.observable(total);
		self.color = ko.observable(color);
	}

	function FireProcedureList(id, date, categoryName, fileName, contentType, fileSize, modifiedBy, modifiedDate) {
		var self = this;
		self.id = ko.observable(id);
		self.date = ko.observable(date.substring(0, 10));
		self.categoryName = ko.observable(categoryName);
		self.fileName = ko.observable(fileName);
		self.contentType = ko.observable(contentType);
		self.fileSize = ko.observable(fileSize);
		self.modifiedBy = ko.observable(modifiedBy);
		self.modifiedDate = ko.observable(ko.utils.unwrapObservable(modifiedDate).substring(0, 10));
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
	self.TrainingReportBeingEdited = ko.observable();
	self.date = ko.observable(Date);
	self.docName = ko.observable();
	self.filterCategory = ko.observable(0);
	self.listColor = ko.observableArray(['#dc3545', '#ffc107', '#22c929', '#646464']);

	selectYear.change(function () {
		self.getData();
	});

	filterCategory.change(function () {
		self.getData();
	});

	self.getYearData = function () {
		$.ajax({
			url: urlPath + "/api/Report/GetDataTrainingReportYear/",
			type: "GET",
			success: function (data) {
				selectYear.empty();
				selectYear.append($("<option></option>").val('').html('Select Year'));
				$.each(data, function (i, year) {
					selectYear.append($("<option></option>").val(year.Year).html(year.Year));
				});
			}
		});
    }

	self.getData = function () {
		$.ajax({
			url: urlPath + "/api/Report/GetDataTrainingReport/" + (selectYear.val() ? selectYear.val() : new Date().getFullYear()) + "/" + (filterCategory.val() ? filterCategory.val() : '0'),
			type: "GET",
			async: false,
			success: function (data) {
				self.dataSum([]);
				self.dataSum(ko.utils.arrayMap(data.m_Item1, function (sum, i) {
					return new DataSum(sum.CategoryName, sum.Total, self.listColor()[i]);
				}));

				self.list([]);
				self.list(ko.utils.arrayMap(data.m_Item2, function (l) {
					var ext = l.FileName.split('.').pop();

					return new FireProcedureList(l.Id, l.Date, l.CategoryName, l.FileName.substring(0, (l.FileName.length - (ext.length + 1))), l.ContentType, l.FileSize, l.ModifiedBy, l.ModifiedDate)
				}));

				document.getElementById("downloadAllReport").href = "GenerateTrainingReport?year=" + (selectYear.val() ? selectYear.val() : new Date().getFullYear()) + "&categoryId=" + (filterCategory.val() ? filterCategory.val() : '0'); 

			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.getCategory = function () {
		$.ajax({
			url: urlPath + "/api/FireProcedure/GetCategoryTraining/",
			type: "GET",
			success: function (data) {
				filterCategory.empty();
				filterCategory.append($("<option></option>").val('0').html('Select Category'));

				self.dataCategory(ko.utils.arrayMap(data, function (ctg) {
					filterCategory.append($("<option></option>").val(ctg.Id).html(ctg.CategoryName));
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
		file_sizeMB = (($("#postedFile")[0].files[0].size / 1024) / 1024).toFixed(4); // MB
		if (file_sizeMB > 2) {
			alert("Please choose a file with maximum size 2 MB");
			return;
        }
		fd.append('FilePath', $("#postedFile")[0].files[0]);
		fd.append('Date', self.date());
		fd.append('DocName', self.docName() + '.' + $("#postedFile")[0].files[0].name.split('.').pop());
		fd.append('CategoryId', self.selectedCategory().id());
		fd.append('Id', 0);

		$('#loading').show();

		$.ajax({
			url: urlPath + "/api/Report/UploadTrainingReport/",
			data: fd,
			processData: false,
			contentType: false,
			type: 'POST',
			success: function (data) {
				$('#loading').hide();
				alert(data);
				self.getData();
				$('#myModal').modal('hide');
				location.reload();
			},
			error: function (xhr) {
                $('#loading').hide();
				alert(xhr.responseText);
			}
		});
	}

	self.uploadUpdateFile = function (doc) {
		var fd = new FormData();
		var file = "";
		var docName = document.getElementById("fileName").value;
		if (!$("#updatedFile")[0].files[0]) {
			alert("Please choose a file");
			return;
		}
		else {
			file_sizeMB = (($("#updatedFile")[0].files[0].size / 1024) / 1024).toFixed(4); // MB
			if (file_sizeMB > 2) {
				alert("Please choose a file with maximum size 2 MB");
				return;
			}
			file = $("#updatedFile")[0].files[0];
			docName += '.' + $("#updatedFile")[0].files[0].name.split('.').pop();
		}
		fd.append('FilePath', file);
		fd.append('Date', doc.date());
		fd.append('DocName', docName);
		fd.append('CategoryId', self.selectedCategory().id());
		fd.append('Id', doc.id());

		$('#loading').show();

		$.ajax({
			url: urlPath + "/api/Report/UploadTrainingReport/",
			data: fd,
			processData: false,
			contentType: false,
			type: 'POST',
			success: function (data) {
				$('#loading').hide();
				alert(data);
				self.getData();
				$('#editModal').modal('hide');
				location.reload();
			},
			error: function (xhr) {
                $('#loading').hide();
				alert(xhr.responseText);
			}
		});
	}


	self.updateData = function (Training) {
		$('#editModal').modal('show');
		var cat = ko.utils.arrayFilter(self.dataCategory(), function (cat) {
			return cat.categoryName() == Training.categoryName();
		});
		self.selectedCategory(cat[0]);
		self.TrainingReportBeingEdited(Training);
		$("#fileName").val(Training.fileName());
	    self.date(new Date(Training.date())).trigger('change');
	};

	self.DeleteTrainingReport = function (FireProcedureList) {
		if (!FireProcedureList) {
			return false;
		}

		var fileName = ko.utils.unwrapObservable(ko.utils.unwrapObservable(FireProcedureList).fileName);
		var id = ko.utils.unwrapObservable(ko.utils.unwrapObservable(FireProcedureList).id);

		if (confirm('Are you sure that you want to delete ' + fileName + '?')) {
			$.ajax({
				type: "POST",
				url: urlPath + "/api/Report/DeleteTrainingReport?id=" + id

			}).done(function () {
				location.reload();
			}).error(function (xhr) {
				var jsonResponse = ko.utils.parseJson(xhr.responseText);
				$("#messages").removeClass("hidden");
				$("#errorMessage").html(jsonResponse.message);
			});
		}
	}

	self.getFile = function (data) {
		window.location = urlPath + "/Home/GetFileTrainingReport/" + data.id();
		
	}

	self.getYearData();
	self.getCategory();
	self.getData();

	$('#tableReport').DataTable({
		"ordering": true,
		"scrollX": "450px"
	});
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('trainingReport'));

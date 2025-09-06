



//var userlistViewModel;

//function UserListViewModel() {
//	var self;
//	self = this;
//	var urlPath = window.location.origin;
//	self.keyword = ko.observable(null);
//	self.rows = ko.observableArray([]);
//	self.role = ko.observable(null);

//	function UserList(id, name, roleName, edit) {
//		var self;

//		self = this;
//		self.id = ko.observable(id);
//		self.name = ko.observable(name);
//		self.roleName = ko.observable(roleName);
//		self.newUser = ko.observable(null);
//		self.newRole = ko.observable(null);
//		self.password = ko.observable(null);
//		self.edit = ko.observable(edit);
//	}

//	self.userLists = ko.observableArray([]);

//	self.getUserList = function () {
//        $.ajax({
//            url: urlPath + "/api/masterSetting/getUser/" + self.keyword(),
//			type: "GET",
//			success: function (data) {

//				self.userLists(ko.utils.arrayMap(data, function (usr) {
//					return new UserList(usr.id, usr.name, usr.roleName, null,null,null,false);
//				}));
//			},
//			error: function (xhr) {
//				alert(xhr.responseText);
//			}
//		});
//	};


//	self.getRoleList = function () {
//		$.ajax({
//			url: urlPath + "/api/masterSetting/getRoles/",
//			type: "GET",
//			success: function (data) {

//				self.role(data);
//			},
//			error: function (xhr) {
//				alert(xhr.responseText);
//			}
//		});
//	};


//	self.editUser = function (data) {
//		if (data.edit()) {
//			var d = ko.toJSON(data);
//			$.ajax({
//				url: urlPath + "/api/masterSetting/updateUser/",
//				type: "POST",
//				data: d,
//				contentType: "application/json; charset=utf-8",
//				success: function (response) {
//					alert("success");

//					data.edit(false);
//					$('#editUser').empty();
//					document.getElementById("deleteUser").disabled = false;
//					$('#editUser').append("<i class='fa fa-pencil'></i>");
				
//				},
//				error: function (xhr) {
//					alert(xhr.responseText);
//				}
//			});

//		}
//		else {
//			data.edit(true);
//			$('#editUser').empty();
//			document.getElementById("deleteUser").disabled = true;
//			$('#editUser').append("<i class='fa fa-check'></i>");
//		}
//	};


//	self.deleteUser = function (data) {
//		if (data.id()) {

//			//data.serviceId()
//			$.ajax({
//				url: urlPath + "/api/masterSetting/deleteUser/" + data.id(),
//				type: "DELETE",
//				success: function (response) {
//					alert("success");

//					self.userLists.remove(data);
//					location.reload();
//				},
//				error: function (xhr) {
//					alert(xhr.responseText);
//				}
//			});

//		}
//		else {
//			self.serviceList.remove(data);
//		}
//	};


//	self.saveUser = function (data) {
//		var d = ko.toJSON(data);
//			$.ajax({
//				url: urlPath + "/api/masterSetting/insertUser/",
//				type: "POST",
//				data: d,
//				contentType: "application/json; charset=utf-8",
//				success: function (response) {
//					alert("success");
//                    location.reload();
//				},
//				error: function (xhr) {
//					alert(xhr.responseText);
//				}
//			});
//	};

//	self.getUserList();
//}

//userlistViewModel = new UserListViewModel();
//ko.applyBindings(userlistViewModel, document.getElementById('masteruser'));

$(document).ready(function () {

    $('#masteruser').DataTable({
        initComplete: function () {
            this.api().columns([]).every(function (i) {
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

                column.data().unique().sort().each(function (d) {
                    t = d;
                    select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
                });
            });
        },
        "ordering": false
    });

});
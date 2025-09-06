var urlPath = window.location.origin;

function UserCategory(id, categoryName) {
    var self = this;
    self.id = ko.observable(id);
    self.categoryName = ko.observable(categoryName); 
}

function loadNonMemberTab(id, email, userName, categoryId, categoryName) {
    var self = this;
    self.id = ko.observable(id);
    self.email = ko.observable(email);
    self.userName = ko.observable(userName);
    self.categoryId = ko.observable(categoryId);
    self.categoryName = ko.observable(categoryName);
}

function loadMemberTab(id, email, userName, categoryId, categoryName) {
    var self = this;
    self.id = ko.observable(id);
    self.email = ko.observable(email);
    self.userName = ko.observable(userName);
    self.categoryId = ko.observable(categoryId);
    self.categoryName = ko.observable(categoryName);
}

function ViewModel() {
    var self = this;

    // Observable array to store the fetched categories
    self.categories = ko.observableArray([]);
    self.member = ko.observableArray([]);
    self.nonMember = ko.observableArray([]);
    self.activeTab = ko.observable('nonMemberTab'); // Set the default active tab
    self.selectedCategoryId = ko.observable(null);
    self.selectedUserId = ko.observableArray([]);
    self.memberTable = null;
    self.nonMemberTable = null;

    // Function to fetch categories using AJAX
    self.getCategories = function () {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/MasterSetting/GetUserCategory/",
            success: function (data) {
                // Map the response data to observable objects and update the array
                self.categories(ko.utils.arrayMap(data, function (item) {
                    return new UserCategory(item.id, item.categoryName);
                }));

            },
            error: function (xhr) {
                // Handle error
                console.error(xhr.responseText);
            }
        });
    };

    self.loadNonMemberTab = function (categoryId) {
        // Load data for the Non Member tab
        // Example: Make an API call to get non-member data for the category
        showLoading();
        $.ajax({
            type: "GET",
            url: urlPath + "/api/MasterSetting/GetUserCategoryNonMember/" + categoryId(),
            async: true,
            success: function (data) {
                // Map the response data to observable objects and update the array
                self.nonMember(ko.utils.arrayMap(data, function (item) {
                    return new loadNonMemberTab(item.id, item.email, item.userName, item.categoryId, item.categoryName);
                }));

                if (self.nonMemberTable) {
                    self.nonMemberTable.clear().rows.add(self.nonMember()).draw();

                } else {
                    self.nonMemberTable = $('#nonMemberTable').DataTable({
                        searching: true,
                        ordering: true,
                        "paging": true,
                        select: true,
                        columns: [
                            { data: "id" },
                            { data: "email" },
                            { data: "userName" },
                            { data: "categoryId" },
                            { data: "categoryName" },
                        ]
                    });
                }

                
            },
            error: function (xhr) {
                // Handle error
                console.error(xhr.responseText);
            },
            complete: function (data) {
                hideLoading();
            }
        });
    };

    self.loadMemberListTab = function (categoryId) {
        // Load data for the Member List tab
        // Example: Make an API call to get member list data for the category
        showLoading();
        $.ajax({
            type: "GET",
            url: urlPath + "/api/MasterSetting/GetUserCategoryMember/" + categoryId(),
            async: true,
            success: function (data) {
                // Map the response data to observable objects and update the array
                self.member(ko.utils.arrayMap(data, function (item) {
                    return new loadMemberTab(item.id, item.email, item.userName, item.categoryId, item.categoryName);
                }));

                if (self.memberTable) {
                    self.memberTable.clear().rows.add(self.member()).draw();

                } else {
                    self.memberTable = $('#memberTable').DataTable({
                        searching: true,
                        ordering: true,
                        "paging": true,
                        columns: [
                            { data: "id" },
                            { data: "email" },
                            { data: "userName" },
                            { data: "categoryId" },
                            { data: "categoryName" }
                        ]
                    });
                }

            },
            error: function (xhr) {
                // Handle error
                console.error(xhr.responseText);
            },
            complete: function (data) {
                hideLoading();
            }
        });
    };

    self.updateCategory = function (category) {
        // Open the modal when the "Update" button is clicked
        $('#categoryModal').modal('show');

        // Set the active tab based on the clicked category
        if (self.activeTab() == 'nonMemberTab') {
            self.activeTab('nonMemberTab');
            self.loadNonMemberTab(category.id);
        } 
        self.selectedCategoryId(category.id);
        // Update the active tab and load data for that tab
        self.activeTab('memberListTab');
        self.loadMemberListTab(category.id);
    };

    self.updateUser = function () {
        var categoryId = self.selectedCategoryId();
        var selectedRows = self.nonMemberTable.rows({ selected: true }).data();
        var idUser = null;
        var selectedUserIds = selectedRows.map(function (row) {
            idUser = row.id;
            return idUser;
        });

        if (selectedUserIds.length > 0) {

            // Rest of your update logic
        } else {
            console.log('No users selected.');
        }

        showLoading();

        $.ajax({
            type: "POST",
            async: true,
            url: urlPath + "/api/MasterSetting/UpdateUserCategory/" + categoryId() + "/" + idUser,
            success: function (data) {
                alert('Success !');
            }

        }).done(function () {
            location.reload();

        }).error(function (xhr) {
            var jsonResponse = ko.utils.parseJson(xhr.responseText);
            $("#messages").removeClass("hidden");
            // $("#errorMessage").html(jsonResponse.message);
        }).complete(function () {
            hideLoading();
        });
    }

    // Call the getCategories function to fetch data when ViewModel is created
    self.getCategories();
}

$(document).ready(function () {
    viewModel = new ViewModel();
    ko.applyBindings(viewModel, document.getElementById('userCategory'));
});
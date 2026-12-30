console.log("LATEST EMPLOYEE.JS FILE LOADED");

const API_URL = "/api/employees";
// GLOBAL VARIABLES

//let allEmployees = [];
let currentPage = 1;
let recordsPerPage = 10;
let sortColumn = "employeeId";
let sortAscending = true;
let editingEmployeeId = null;
let latestRequestId = 0;
let totalPages = 1;
let messageTimer;


// HTML ELEMENTS

const employeeListSection =
    document.getElementById("employeeListSection");

const employeeFormSection =
    document.getElementById("employeeFormSection");

const employeeForm =
    document.getElementById("employeeForm");

const addEmployeeButton =
    document.getElementById("addEmployeeButton");

const cancelButton =
    document.getElementById("cancelButton");

const formTitle =
    document.getElementById("formTitle");

const saveButton =
    document.getElementById("saveButton");


// SHOW EMPLOYEE LIST

function showEmployeeList() {

    employeeFormSection.style.display = "none";

    employeeListSection.style.display = "block";
}


// SHOW EMPLOYEE FORM

function showEmployeeForm() {

    employeeListSection.style.display = "none";

    employeeFormSection.style.display = "block";
}


// DISPLAY SUCCESS AND ERROR MESSAGES

function showMessage(message, type) {

    const messageBox =
        document.getElementById("messageBox");

    clearTimeout(messageTimer);

    messageBox.textContent = message;

    messageBox.className = type;

    messageTimer = setTimeout(function () {

        messageBox.className = "";

        messageBox.textContent = "";

    }, 5000);
}


// GET ALL EMPLOYEES

// LOAD EMPLOYEE MANAGEMENT DATA

async function getEmployees() {

    try {

        await Promise.all([

            updateDashboard(),

            loadDepartments()

        ]);

        await getPaginatedEmployees();

    } catch (error) {

        console.error("Error loading application:", error);

        showMessage(
            error.message || "Unable to load employees.",
            "error"
        );
    }
}

// GET PAGINATED EMPLOYEES

async function getPaginatedEmployees() {

    const requestId = ++latestRequestId;

    try {

        const params = new URLSearchParams({

            search: document.getElementById("searchInput")
                .value.trim(),

            department: document.getElementById("departmentFilter")
                .value,

            status: document.getElementById("statusFilter")
                .value,

            sortBy: sortColumn,

            sortAscending: sortAscending,

            pageNumber: currentPage,

            pageSize: recordsPerPage

        });

        const response = await authFetch(
            `${API_URL}/paginated?${params.toString()}`
        );

        if (!response.ok) {

            throw new Error(await getApiError(response));
        }

        const result = await response.json();

        if (requestId !== latestRequestId) {

            return;
        }

        console.log("Paginated employees:", result);

        currentPage = result.pageNumber;

        totalPages = Math.max(1, result.totalPages);

        displayEmployees(result.data);

        document.getElementById("pageInfo").textContent =
            `Page ${currentPage} of ${totalPages}`;

        document.getElementById("prevPage").disabled =
            currentPage <= 1;

        document.getElementById("nextPage").disabled =
            currentPage >= totalPages;

        document.getElementById("employeeCount").textContent =
            `Total Employees: ${result.totalRecords}`;

    } catch (error) {

        if (requestId !== latestRequestId) {

            return;
        }

        console.error("Pagination Error:", error);

        showMessage(error.message, "error");
    }
}

// DISPLAY EMPLOYEES

function displayEmployees(employees) {

    const table = document.getElementById("employeeTable");

    table.innerHTML = "";

    if (employees.length === 0) {

        const row = document.createElement("tr");

        const cell = document.createElement("td");

        cell.colSpan = isAdmin() ? 7 : 6;

        cell.textContent = "No employees found.";

        cell.style.textAlign = "center";

        row.appendChild(cell);

        table.appendChild(row);

        return;
    }

    employees.forEach(employee => {

        const row = document.createElement("tr");

        const values = [

            employee.employeeId,

            employee.employeeName,

            employee.employeeEmail,

            employee.department,

            employee.jobTitle,

            employee.status

        ];

        values.forEach(value => {

            const cell = document.createElement("td");

            cell.textContent = value ?? "";

            row.appendChild(cell);

        });

        // ACTIONS COLUMN - ADMIN ONLY

        if (isAdmin()) {

            const actionCell = document.createElement("td");

            // EDIT BUTTON

            const editButton = document.createElement("button");

            editButton.textContent = "Edit";

            editButton.type = "button";

            editButton.className = "edit-btn";

            editButton.addEventListener("click", function () {

                editEmployee(employee);

            });

            actionCell.appendChild(editButton);

            // DELETE BUTTON

            const deleteButton = document.createElement("button");

            deleteButton.textContent = "Delete";

            deleteButton.type = "button";

            deleteButton.className = "delete-btn";

            deleteButton.addEventListener("click", function () {

                deleteEmployee(employee.employeeId);

            });

            actionCell.appendChild(deleteButton);

            row.appendChild(actionCell);
        }

        table.appendChild(row);

    });
}

// LOAD DEPARTMENTS FROM API


async function loadDepartments() {

    try {

        const response = await authFetch(`${API_URL}/departments`);

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const departments = await response.json();

        const departmentFilter =
            document.getElementById("departmentFilter");

        const selectedDepartment = departmentFilter.value;

        departmentFilter.innerHTML =
            '<option value="">All Departments</option>';

        departments.forEach(department => {

            const option = document.createElement("option");

            option.value = department;
            option.textContent = department;

            departmentFilter.appendChild(option);

        });

        if (departments.includes(selectedDepartment)) {

            departmentFilter.value = selectedDepartment;

        }

        console.log("Departments:", departments);

    } catch (error) {

        console.error("Department error:", error);

        showMessage(
            error.message || "Unable to load departments.",
            "error"
        );
    }
}

async function refreshEmployeeData() {

    await loadDepartments();

    await updateDashboard();

    await getPaginatedEmployees();

}

// UPDATE DASHBOARD

// UPDATE DASHBOARD FROM API


async function updateDashboard() {

    try {

        const response = await authFetch(`${API_URL}/dashboard`);

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }
        const dashboard = await response.json();

        document.getElementById("totalEmployees").textContent =
            dashboard.totalEmployees;

        document.getElementById("activeEmployees").textContent =
            dashboard.activeEmployees;

        document.getElementById("inactiveEmployees").textContent =
            dashboard.inactiveEmployees;

        document.getElementById("totalDepartments").textContent =
            dashboard.totalDepartments;

        console.log("Dashboard statistics:", dashboard);

    } catch (error) {

        console.error("Dashboard error:", error);

        showMessage(
            error.message || "Unable to load dashboard.",
            "error"
        );
    }
}


// FILTER EMPLOYEES

function filterEmployees() {

    currentPage = 1;

    getPaginatedEmployees();
}


// SEARCH AND FILTER EVENT LISTENERS

document.getElementById("searchInput")
    .addEventListener("input", filterEmployees);

document.getElementById("departmentFilter")
    .addEventListener("change", filterEmployees);

document.getElementById("statusFilter")
    .addEventListener("change", filterEmployees);


// PREVIOUS PAGE

document.getElementById("prevPage")
    .addEventListener("click", function () {

        if (currentPage > 1) {

            currentPage--;

            getPaginatedEmployees();
        }
    });


// NEXT PAGE

document.getElementById("nextPage")
    .addEventListener("click", function () {

        if (currentPage < totalPages) {

            currentPage++;

            getPaginatedEmployees();
        }
    });


// CHANGE PAGE SIZE

document.getElementById("pageSize")
    .addEventListener("change", function () {

        recordsPerPage = Number(this.value);

        currentPage = 1;

        getPaginatedEmployees();

    });


// COLUMN SORTING EVENT LISTENERS

document.querySelectorAll("th[data-sort]")
    .forEach(header => {

        header.addEventListener("click", function () {

            const selectedColumn = this.dataset.sort;

            if (sortColumn === selectedColumn) {

                sortAscending = !sortAscending;

            } else {

                sortColumn = selectedColumn;

                sortAscending = true;
            }

            currentPage = 1;

            getPaginatedEmployees();

        });
    });
// ADD EMPLOYEE BUTTON

addEmployeeButton.addEventListener("click", function () {

    if (!isAdmin()) {

        showMessage(
            "Access denied. Only Admin can add employees.",
            "error"
        );

        return;
    }

    editingEmployeeId = null;

    employeeForm.reset();

    formTitle.textContent = "Add New Employee";

    saveButton.textContent = "Save Employee";

    showEmployeeForm();

});

// EDIT EMPLOYEE

function editEmployee(employee) {
    if (!isAdmin()) {

        showMessage("Access denied.", "error");

        return;
    }

    editingEmployeeId = employee.employeeId;

    document.getElementById("employeeName").value =
        employee.employeeName;

    document.getElementById("employeeEmail").value =
        employee.employeeEmail;

    document.getElementById("department").value =
        employee.department;

    document.getElementById("jobTitle").value =
        employee.jobTitle;

    document.getElementById("status").value =
        employee.status;

    formTitle.textContent = "Edit Employee";

    saveButton.textContent = "Update Employee";

    showEmployeeForm();
}


// CANCEL BUTTON

cancelButton.addEventListener("click", function () {

    editingEmployeeId = null;

    employeeForm.reset();

    showEmployeeList();

});


// READ BACKEND ERROR MESSAGE

async function getApiError(response) {

    const errorText = await response.text();

    let message = `Request failed (${response.status})`;

    try {

        const errorData = JSON.parse(errorText);

        if (response.status >= 500) {

            message += ": An unexpected error occurred. Please try again later.";

        } else if (errorData.errors) {

            message += ": " +
                Object.values(errorData.errors)
                    .flat()
                    .join(" ");

        } else {

            message += ": " +
                (errorData.detail ||
                    errorData.message ||
                    errorData.title ||
                    "Please check your details.");
        }

        if (errorData.traceId) {

            console.error("Trace ID:", errorData.traceId);

            if (response.status >= 500) {

                message += ` Reference ID: ${errorData.traceId}`;
            }
        }

    } catch {

        if (response.status >= 500) {

            message += ": An unexpected error occurred. Please try again later.";

        } else if (
            errorText.trim() &&
            response.headers.get("content-type")?.includes("text/plain")
        ) {

            message += ": " + errorText.trim();
        }
    }

    console.error("API request failed:", response.status);

    return message;
}

// ADD OR UPDATE EMPLOYEE

employeeForm.addEventListener("submit", async function (event) {

    event.preventDefault();
    if (!isAdmin()) {

        showMessage("Access denied.", "error");

        return;
    }

    const employee = {

        employeeName:
            document.getElementById("employeeName").value.trim(),

        employeeEmail:
            document.getElementById("employeeEmail").value.trim(),

        department:
            document.getElementById("department").value.trim(),

        jobTitle:
            document.getElementById("jobTitle").value.trim(),

        status:
            document.getElementById("status").value

    };


    // VALIDATE EMPLOYEE DETAILS

    if (!employee.employeeName) {

        showMessage("Employee name is required.", "error");

        return;
    }


    if (!employee.employeeEmail) {

        showMessage("Employee email is required.", "error");

        return;
    }


    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailPattern.test(employee.employeeEmail)) {

        showMessage(
            "Please enter a valid email address.",
            "error"
        );

        return;
    }


    if (!employee.department) {

        showMessage("Department is required.", "error");

        return;
    }


    if (!employee.jobTitle) {

        showMessage("Job title is required.", "error");

        return;
    }


    if (!employee.status) {

        showMessage("Please select a status.", "error");

        return;
    }


    // SAVE EMPLOYEE

    try {

        let url = API_URL;

        let method = "POST";


        // UPDATE EXISTING EMPLOYEE

        if (editingEmployeeId !== null) {

            url = `${API_URL}/${editingEmployeeId}`;

            method = "PUT";

            employee.employeeId = editingEmployeeId;
        }


        // DISABLE SAVE BUTTON

        saveButton.disabled = true;


        // DISPLAY REQUEST DETAILS IN CONSOLE

        console.log("Request URL:", url);

        console.log("Request Method:", method);

        //console.log("Employee Data:", employee);


        // SEND API REQUEST

        const response = await authFetch(url, {

            method: method,

            headers: {

                "Content-Type": "application/json"

            },

            body: JSON.stringify(employee)

        });


        // HANDLE BACKEND ERRORS

        if (!response.ok) {

            const errorMessage = await getApiError(response);

            throw new Error(errorMessage);
        }


        // SUCCESS MESSAGE

        if (method === "POST") {

            showMessage(
                "Employee added successfully!",
                "success"
            );

        } else {

            showMessage(
                "Employee updated successfully!",
                "success"
            );
        }


        // RESET FORM

        editingEmployeeId = null;

        employeeForm.reset();

        showEmployeeList();

        await refreshEmployeeData();
    } catch (error) {

        console.error("Error saving employee:", error);

        showMessage(
            error.message || "Unable to save employee.",
            "error"
        );

    } finally {

        saveButton.disabled = false;
    }

});

// DELETE EMPLOYEE

async function deleteEmployee(employeeId) {
    if (!isAdmin()) {

        showMessage("Access denied.", "error");

        return;
    }

    const confirmDelete = confirm(
        "Are you sure you want to delete this employee?"
    );

    if (!confirmDelete) {
        return;
    }

    try {

        const response = await authFetch(
            `${API_URL}/${employeeId}`,
            {
                method: "DELETE"
            }
        );

        // HANDLE DELETE ERRORS

        if (!response.ok) {

            const errorMessage = await getApiError(response);

            throw new Error(errorMessage);
        }

        // SUCCESS MESSAGE

        showMessage(
            "Employee deleted successfully!",
            "success"
        );

        // REFRESH DASHBOARD, DEPARTMENTS AND TABLE

        await refreshEmployeeData();

    } catch (error) {

        console.error("Error deleting employee:", error);

        showMessage(
            error.message || "Unable to delete employee.",
            "error"
        );
    }
}
// APPLY ROLE PERMISSIONS


// APPLY ROLE PERMISSIONS

// APPLY ROLE PERMISSIONS

function applyRolePermissions() {

    const admin = isAdmin();

    const addButton =
        document.getElementById("addEmployeeButton");

    const actionsColumn =
        document.getElementById("actionsColumn");

    if (addButton) {

        addButton.hidden = !admin;
    }

    if (actionsColumn) {

        actionsColumn.hidden = !admin;
    }
}
// DISPLAY LOGGED-IN USER

function displayLoggedInUser() {

    const usernameElement =
        document.getElementById("loggedInUsername");

    const roleElement =
        document.getElementById("loggedInRole");

    if (usernameElement) {

        usernameElement.textContent =
            getUsername() || "User";
    }

    if (roleElement) {

        roleElement.textContent =
            getUserRole() || "";
    }
}

// LOGOUT BUTTON

const logoutButton =
    document.getElementById("logoutButton");

if (logoutButton) {

    logoutButton.addEventListener(
        "click",
        logout
    );
}



// INITIALIZE APPLICATION

if (requireAuth()) {

    recordsPerPage =
        Number(document.getElementById("pageSize").value) || 10;

    displayLoggedInUser();

    applyRolePermissions();

    showEmployeeList();

    refreshEmployeeData();
}



const AUTH_API_URL =
    "https://localhost:7148/api/Auth";


// DISPLAY AUTHENTICATION MESSAGE

function showAuthMessage(message, type = "error") {

    const messageBox =
        document.getElementById("authMessage");

    if (!messageBox) return;

    messageBox.textContent = message;

    messageBox.className =
        `auth-message ${type}`;
}


// GET API ERROR

async function getAuthError(response) {

    try {

        const data = await response.json();

        if (data.errors) {

            return Object.values(data.errors)
                .flat()
                .join(" ");
        }

        return data.message ||
            data.title ||
            "Something went wrong.";

    } catch {

        return `Request failed (${response.status}).`;
    }
}

// USER REGISTRATION

const registerForm =
    document.getElementById("registerForm");

if (registerForm) {

    registerForm.addEventListener(
        "submit",
        async function (event) {

            event.preventDefault();

            const username =
                document.getElementById("username")
                    .value.trim();

            const email =
                document.getElementById("email")
                    .value.trim();

            const password =
                document.getElementById("password").value;

            const confirmPassword =
                document.getElementById("confirmPassword").value;


            // VALIDATE PASSWORD

            if (password.length < 15) {

                showAuthMessage(
                    "Password must contain at least 15 characters."
                );

                return;
            }

            if (password !== confirmPassword) {

                showAuthMessage(
                    "Passwords do not match."
                );

                return;
            }


            const user = {

                username: username,

                email: email,

                password: password
            };

            const button =
                registerForm.querySelector(
                    "button[type='submit']"
                );

            button.disabled = true;

            try {

                const response = await fetch(
                    `${AUTH_API_URL}/register`,
                    {
                        method: "POST",

                        headers: {
                            "Content-Type": "application/json"
                        },

                        body: JSON.stringify(user)
                    }
                );

                if (!response.ok) {

                    showAuthMessage(
                        await getAuthError(response)
                    );

                    button.disabled = false;

                    return;
                }

                showAuthMessage(
                    "Registration successful! Redirecting to login...",
                    "success"
                );

                setTimeout(() => {

                    window.location.href = "login.html";

                }, 1500);

            } catch (error) {

                showAuthMessage(
                    "Unable to connect to the server."
                );

                button.disabled = false;
            }
        }
    );
}

// USER REGISTRATION



// USER LOGIN

const loginForm =
    document.getElementById("loginForm");

if (loginForm) {

    loginForm.addEventListener(
        "submit",
        async function (event) {

            event.preventDefault();

            const email =
                document.getElementById("email")
                    .value.trim();

            const password =
                document.getElementById("password").value;

            const credentials = {

                email: email,

                password: password
            };

            const button =
                loginForm.querySelector(
                    "button[type='submit']"
                );

            button.disabled = true;

            try {

                const response = await fetch(
                    `${AUTH_API_URL}/login`,
                    {
                        method: "POST",

                        headers: {
                            "Content-Type": "application/json"
                        },

                        body: JSON.stringify(credentials)
                    }
                );

                if (!response.ok) {

                    showAuthMessage(
                        await getAuthError(response)
                    );

                    return;
                }

                const data = await response.json();

                if (!data.token) {

                    showAuthMessage(
                        "Authentication token was not received."
                    );

                    return;
                }


                // STORE AUTHENTICATION DETAILS

                sessionStorage.setItem(
                    "token",
                    data.token
                );

                sessionStorage.setItem(
                    "username",
                    data.username
                );

                sessionStorage.setItem(
                    "role",
                    data.role
                );

                sessionStorage.setItem(
                    "userId",
                    String(data.userId)
                );


                // REDIRECT TO DASHBOARD

                window.location.replace("index.html");

            } catch (error) {

                showAuthMessage(
                    "Unable to connect to the server."
                );

            } finally {

                button.disabled = false;
            }
        }
    );
}

// GET AUTHENTICATION DETAILS

function getToken() {

    return sessionStorage.getItem("token");
}

function getUserRole() {

    return sessionStorage.getItem("role");
}

function getUsername() {

    return sessionStorage.getItem("username");
}

function isAdmin() {

    return getUserRole() === "Admin";
}


// CHECK AUTHENTICATION

function requireAuth() {

    if (!getToken()) {

        window.location.replace("login.html");

        return false;
    }

    return true;
}


// LOGOUT

function logout() {

    sessionStorage.removeItem("token");

    sessionStorage.removeItem("username");

    sessionStorage.removeItem("role");

    sessionStorage.removeItem("userId");

    window.location.replace("login.html");
}

// AUTHENTICATED API REQUEST

// AUTHENTICATED API REQUEST

async function authFetch(url, options = {}) {

    const token = getToken();

    if (!token) {

        logout();

        throw new Error("Authentication required.");
    }

    const headers = new Headers(
        options.headers || {}
    );

    headers.set(
        "Authorization",
        `Bearer ${token}`
    );

    const response = await fetch(url, {

        ...options,

        headers: headers
    });

    // 401 UNAUTHORIZED

    if (response.status === 401) {

        logout();

        throw new Error(
            "Session expired. Please log in again."
        );
    }

    // 403 FORBIDDEN

    if (response.status === 403) {

        throw new Error(
            "Access denied. You do not have permission to perform this action."
        );
    }

    return response;
}
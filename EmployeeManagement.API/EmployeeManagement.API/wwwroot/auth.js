
const AUTH_API_URL = "/api/Auth";


// PREVENT SIMULTANEOUS REFRESH REQUESTS

let refreshPromise = null;
let isLoggingOut = false;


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


// SAVE AUTHENTICATION SESSION

function saveSession(data) {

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
}


// CLEAR AUTHENTICATION SESSION

function clearSession() {

    sessionStorage.removeItem("token");

    sessionStorage.removeItem("username");

    sessionStorage.removeItem("role");

    sessionStorage.removeItem("userId");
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
                username,
                email,
                password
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

                        credentials: "include",

                        headers: {
                            "Content-Type": "application/json",
                            "X-CSRF-Protection": "1"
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
                email,
                password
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

                        credentials: "include",

                        headers: {
                            "Content-Type": "application/json",
                            "X-CSRF-Protection": "1"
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

                saveSession(data);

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


// REFRESH ACCESS TOKEN

async function refreshAccessToken() {

    if (isLoggingOut) {

        return false;
    }

    if (refreshPromise) {

        return refreshPromise;
    }

    refreshPromise = (async () => {

        const response = await fetch(
            `${AUTH_API_URL}/refresh`,
            {
                method: "POST",

                credentials: "include",

                headers: {
                    "X-CSRF-Protection": "1"
                }
            }
        );

        if (response.status === 401) {

            return false;
        }

        if (!response.ok) {

            throw new Error(
                "Unable to refresh the session."
            );
        }

        const data = await response.json();

        if (!data.token || isLoggingOut) {

            return false;
        }

        saveSession(data);

        return true;

    })();

    try {

        return await refreshPromise;

    } finally {

        refreshPromise = null;
    }
}


// SECURE LOGOUT

async function logout() {

    if (isLoggingOut) return;

    isLoggingOut = true;

    try {

        // WAIT FOR ANY EXISTING REFRESH REQUEST

        if (refreshPromise) {

            try {

                await refreshPromise;

            } catch {

                // CONTINUE WITH LOGOUT
            }
        }

        const response = await fetch(
            `${AUTH_API_URL}/logout`,
            {
                method: "POST",

                credentials: "include",

                headers: {
                    "X-CSRF-Protection": "1"
                }
            }
        );

        if (!response.ok) {

            throw new Error(
                "Server logout failed."
            );
        }

    } catch (error) {

        console.error("Logout error:", error);

        alert(
            "Server logout could not be confirmed. " +
            "Your local session will be cleared."
        );

    } finally {

        clearSession();

        window.location.replace("login.html");
    }
}


// AUTHENTICATED API REQUEST

async function authFetch(url, options = {}) {

    const requestUrl = new URL(
        url,
        window.location.origin
    );

    // PREVENT SENDING TOKENS TO OTHER ORIGINS

    if (requestUrl.origin !== window.location.origin) {

        throw new Error(
            "Invalid API origin."
        );
    }

    if (isLoggingOut) {

        throw new Error(
            "Logout is in progress."
        );
    }

    const token = getToken();

    if (!token) {

        clearSession();

        window.location.replace("login.html");

        throw new Error(
            "Authentication required."
        );
    }

    // SEND REQUEST WITH ACCESS TOKEN

    async function sendRequest(accessToken) {

        const headers = new Headers(
            options.headers || {}
        );

        headers.set(
            "Authorization",
            `Bearer ${accessToken}`
        );

        return fetch(requestUrl, {

            ...options,

            headers: headers,

            credentials: "include"
        });
    }

    let response = await sendRequest(token);


    // 401 UNAUTHORIZED

    if (response.status === 401) {

        let refreshed = false;

        // CHECK WHETHER ANOTHER REQUEST
        // ALREADY REFRESHED THE TOKEN

        if (getToken() && getToken() !== token) {

            refreshed = true;

        } else {

            refreshed = await refreshAccessToken();
        }

        if (!refreshed || isLoggingOut) {

            if (!isLoggingOut) {

                clearSession();

                window.location.replace("login.html");
            }

            throw new Error(
                "Session expired. Please log in again."
            );
        }

        // RETRY ORIGINAL REQUEST ONCE

        response = await sendRequest(getToken());
    }


    // SESSION STILL UNAUTHORIZED

    if (response.status === 401) {

        clearSession();

        window.location.replace("login.html");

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

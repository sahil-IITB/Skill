const getUserName = document.querySelector("#user");
const formSubmit = document.querySelector(".form");
const mainContainer = document.querySelector(".main-container");
async function myCustomFetcher(url, options) {
    const response = await fetch(url, options);
    if (!response.ok) {
        throw new Error(`Network Response was not ok - status: ${response.status}`);
    }
    const data = await response.json();
    // console.log(data);
    return data;
}
const showResultUI = (singleUser) => {
    const { avatar_url, login, url, location } = singleUser;
    mainContainer.insertAdjacentHTML("beforeend", `
            <div class='card'>
                <img src=${avatar_url} alt=${login} />
                <hr />
                <div class="card-footer">
                    <img src="${avatar_url}" alt=${login} />
                    <a href=${url} target="_blank">Github</a>
                </div>
            </div>
        `);
};
function fetchUserData(url) {
    myCustomFetcher(url, {}).then((userInfo) => {
        for (const singleUser of userInfo) {
            showResultUI(singleUser);
        }
    });
}
// fetchUserData("https://api.github.com/users");
formSubmit.addEventListener("submit", async (e) => {
    e.preventDefault();
    const searchTerm = getUserName.value.toLowerCase().trim();
    try {
        const url = `https://api.github.com/users`;
        const allUserData = await myCustomFetcher(url, {});
        const matchingUsers = allUserData.filter((user) => {
            return user.login.toLowerCase().includes(searchTerm);
        });
        // console.log(matchingUsers);
        mainContainer.innerHTML = "";
        if (matchingUsers.length === 0) {
            mainContainer?.insertAdjacentHTML("beforeend", `
                    <p class="empty-msg">No matching users found.</p>
                `);
            return;
        }
        for (const singleUser of matchingUsers) {
            showResultUI(singleUser);
        }
    }
    catch (error) {
        console.log(error);
    }
});
export {};

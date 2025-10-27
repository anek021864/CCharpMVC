 
let cookies = document.cookie.split("; "); // split cookie string by semicolon and space
let cookieObj = {};

cookies.forEach((cookie) => {
    let [name, value] = cookie.split("=");
    cookieObj[name] = value;
});
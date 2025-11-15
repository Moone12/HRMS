const TOKEN_KEY = "token_key";
// 将token信息存储到localStorage中。
export function setTokenInfo(token) {
 localStorage.setItem(TOKEN_KEY,token)   
}
export function getTokenInfo() {
    return localStorage.getItem(TOKEN_KEY);
}
export function removeTokenInfo() {
    localStorage.removeItem(TOKEN_KEY);
}
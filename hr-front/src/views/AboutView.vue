<template>
  <div class="about">
    <h1>This is an about page</h1>
    <button @click="handleLogin">登录</button>
  </div>
</template>
<script>
import { login } from "@/api/user";
export default {
  name: "AboutComp",
  setup() {
    const handleLogin = async () => {
      await login({});
    };
    return {
      handleLogin,
    };
  },
};
</script>

<template>
    <button class="btn">
        <slot>Gửi thông tin</slot>
    </button>
</template>
<style scoped>
    .btn{
        background-color: blue;
        color: white;
        padding: 10px 20px;
        border-radius: 5px;
        border: none;
    }
</style>
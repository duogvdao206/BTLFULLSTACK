<script setup>
    import { useCounter } from '@/composable/useCounter'
    const {count,doubleCount,increment,decrement} = useCounter()
</script>
<template>
    <h2>Counter A</h2>
    <p>Giá trị: {{ count }}</p>
    <p>Gấp đôi: {{ doubleCount }}</p>
    <button @click="increment">Tăng</button>
    <button @click="decrement">Giảm</button>
</template>
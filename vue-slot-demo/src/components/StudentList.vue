<script setup>
    const students = [
        { id: 1, name: 'Nguyễn Văn A', age: 20 },
        { id: 2, name: 'Trần Thị B', age: 21 },
        { id: 3, name: 'Lê Văn C', age: 22 },
    ]
</script>
<template>
    <div>
        <slot :students="students"></slot>
    </div>
</template>
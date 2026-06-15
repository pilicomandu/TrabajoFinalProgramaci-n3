<script setup>
import { ref, onMounted } from 'vue'

const transactions = ref([])

async function obtenerTransacciones() {
    const response = await fetch('https://localhost:7075/api/Transactions')

    const data = await response.json()

    transactions.value = data
}
onMounted(() => {
    obtenerTransacciones()
})
</script>

<template>
    <h2>Historial de Movimientos</h2>

    <p>Cantidad de registros: {{ transactions.length }}</p>
<table border="1">
    <thead>
        <tr>
            <th>Id</th>
            <th>Criptomoneda</th>
            <th>Acción</th>
            <th>Cantidad</th>
        </tr>
    </thead>

    <tbody>
        <tr v-for="transaction in transactions" :key="transaction.id">
            <td>{{ transaction.id }}</td>
            <td>{{ transaction.cryptoCode }}</td>
            <td>{{ transaction.action }}</td>
            <td>{{ transaction.cryptoAmount }}</td>
        </tr>
    </tbody>
</table>
</template>
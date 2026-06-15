<script setup>
import { ref } from 'vue'

const cryptoCode = ref('')
const cryptoAmount = ref(0)
const dateTime = ref('')
async function guardarCompra() {
    if (!cryptoCode.value) {
    alert("Debe seleccionar una criptomoneda")
    return
  }

  if (cryptoAmount.value <= 0) {
    alert("La cantidad debe ser mayor a cero")
    return
  }

  const transaction = {
    cryptoCode: cryptoCode.value,
    action: "purchase",
    cryptoAmount: cryptoAmount.value,
    dateTime: dateTime.value
  }

  const response = await fetch("https://localhost:7075/api/Transactions", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(transaction)
  })

  if (response.ok) {
  cryptoCode.value = ''
  cryptoAmount.value = 0
  dateTime.value = ''

  alert('Compra guardada correctamente')
  window.location.reload()
}
}
</script>

<template>
  <h2>Nueva Compra</h2>

  <div>
    <label>Criptomoneda:</label>
    <select v-model="cryptoCode">
    <option value="">Seleccione una criptomoneda</option>
    <option value="btc">Bitcoin</option>
    <option value="eth">Ethereum</option>
    <option value="usdc">USDC</option>
    </select>
</div>

  <br />

  <div>
    <label>Cantidad:</label>
    <input type="number" step="0.00001" v-model="cryptoAmount" />
  </div>

  <br />

  <div>
    <label>Fecha:</label>
    <input type="datetime-local" v-model="dateTime" />
  </div>

  <br />

 <button @click="guardarCompra">Guardar</button>
</template>
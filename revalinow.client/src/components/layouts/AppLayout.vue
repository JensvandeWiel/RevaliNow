<script setup lang="ts">
import MenuLink from '@/components/ui/MenuLink.vue';
import MenuItem from "@/components/ui/MenuItem.vue";
import {useAuthStore} from "@/stores/auth-store.ts";
import {useRouter} from "vue-router";
import {LogOut} from "lucide-vue-next";


const authStore = useAuthStore();
const router = useRouter();

</script>

<template>
  <div class="flex min-h-screen bg-base-200">
    <aside class="w-64 p-4">
      <ul class="menu menu-vertical bg-base-100 w-full h-full rounded-box">
        <MenuLink to="/" label="RevaliNow" class="text-base-content text-xl" isTitle />
        <MenuItem end>
          <button @click="authStore.logout(router)">
            <LogOut class="w-5 h-5" />
            Log Uit
          </button>
        </MenuItem>
      </ul>
    </aside>
    <main class="flex-1 p-4">
      <RouterView />
    </main>
  </div>
</template>

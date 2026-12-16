import { Suspense } from "react";
import { signOut } from "@/auth";
import { userApi } from "@/lib/api";

/** Admin screen strings, kept in one place. */
const text = {
  title: "لوحة الإدارة",
  empty: "لا توجد شاشات بعد. تبدأ الشاشات في المرحلة الثانية.",
  signedInAs: "مسجّل الدخول باسم",
  roles: "الأدوار",
  signOut: "تسجيل الخروج",
  loading: "جارٍ التحميل…",
  apiRefused: "رفض الخادم الطلب. سجّل الدخول من جديد.",
};

/** Asks the .NET API who we are: proves the Keycloak ticket travels from Next.js to the API. */
async function CurrentUserCard() {
  const { data, error } = await (await userApi()).GET("/api/v1/me");
  if (error || !data) {
    return <p className="text-red-700">{text.apiRefused}</p>;
  }
  return (
    <div className="rounded-lg border border-neutral-200 bg-white p-4">
      <p>
        {text.signedInAs} <strong>{data.name}</strong> ({data.email})
      </p>
      <p className="text-sm text-neutral-600">
        {text.roles}: {data.roles.join("، ")}
      </p>
    </div>
  );
}

/** Empty admin home for phase 0: who is logged in, and a sign-out button. */
export default function AdminPage() {
  return (
    <main className="mx-auto w-full max-w-3xl flex-1 space-y-4 p-6">
      <h1 className="text-2xl font-semibold">{text.title}</h1>
      <Suspense fallback={<p>{text.loading}</p>}>
        <CurrentUserCard />
      </Suspense>
      <p className="text-neutral-600">{text.empty}</p>
      <form
        action={async () => {
          "use server";
          await signOut({ redirectTo: "/ar" });
        }}
      >
        <button type="submit" className="rounded-md bg-neutral-900 px-4 py-2 text-white">
          {text.signOut}
        </button>
      </form>
    </main>
  );
}

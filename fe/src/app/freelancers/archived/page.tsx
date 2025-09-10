import FreelancerTable from "@/components/FreelancerTable";

export default function ArchivedPage() {
  return (
    <div className="min-h-screen bg-gray-100 dark:bg-gray-900 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-7xl mx-auto bg-white dark:bg-gray-800 p-8 rounded-xl shadow-lg">
        <header className="mb-8 border-b border-gray-200 dark:border-gray-700 pb-4">
          <h1 className="text-4xl font-extrabold text-gray-900 dark:text-white">
            Freelancer List (Archived)
          </h1>
          <p className="mt-2 text-lg text-gray-600 dark:text-gray-400">
            A list of all freelancers who have been archived from the active database.
          </p>
        </header>
        <FreelancerTable view="archived" />
      </div>
    </div>
  );
}
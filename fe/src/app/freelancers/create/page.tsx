'use client';

import { useRouter } from 'next/navigation';
import Link from 'next/link';
import FreelancerForm from '@/components/FreelancerForm';

const BASE_API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5228';

export default function CreateFreelancerPage() {
  const router = useRouter();

  const handleSubmit = async (data: any) => {
    try {
      const res = await fetch(`${BASE_API_URL}/freelancers`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data),
      });

      if (!res.ok) {
        throw new Error('Failed to create freelancer');
      }

      router.push('/freelancers');
    } catch (err) {
      console.error('Create error:', err);
      // You can add a toast notification or an error message here
    }
  };

  return (
    <div className="min-h-screen bg-gray-100 dark:bg-gray-900 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-3xl mx-auto bg-white dark:bg-gray-800 p-8 rounded-xl shadow-lg">
        <div className="flex items-center justify-between mb-8">
          <h1 className="text-3xl font-extrabold text-gray-900 dark:text-white">
            Add a New Freelancer
          </h1>
          <Link
            href="/freelancers"
            className="text-sm font-medium text-indigo-600 hover:text-indigo-500 dark:text-indigo-400 dark:hover:text-indigo-300 transition-colors duration-200"
          >
            ← Back to list
          </Link>
        </div>

        <FreelancerForm mode="create" onSubmit={handleSubmit} />
      </div>
    </div>
  );
}
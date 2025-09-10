// pages/index.tsx

import React from 'react';
import Head from 'next/head';
import Link from 'next/link';

const LandingPage = () => {
  return (
    <>
      <Head>
        <title>CDN - Freelancer Management System</title>
        <meta name="description" content="Centralized database for managing your company's freelance talent." />
        <link rel="icon" href="/favicon.ico" />
      </Head>

      <div className="min-h-screen bg-gray-50 dark:bg-gray-900 text-gray-900 dark:text-gray-100 transition-colors duration-300 flex items-center justify-center">
        <main className="max-w-4xl mx-auto px-4 py-16 text-center">
          <header className="mb-8">
            <h1 className="text-4xl md:text-5xl font-extrabold text-green-700 dark:text-green-400">
              CDN Freelancer Management System
            </h1>
            <p className="mt-4 text-lg text-gray-600 dark:text-gray-400">
              Your centralized hub for managing, tracking, and organizing all of your freelance talent.
            </p>
          </header>

          <section className="bg-white dark:bg-gray-800 p-8 md:p-12 rounded-lg shadow-xl border-t-4 border-green-500 dark:border-green-600">
            <h2 className="text-2xl font-semibold mb-4 text-gray-800 dark:text-gray-200">
              Access Your Freelancer Database
            </h2>
            <p className="text-gray-600 dark:text-gray-400 mb-8">
              Navigate to your complete list of freelance developers, view their profiles, and manage their projects.
            </p>
            <Link href="/freelancers" passHref>
              <button className="bg-green-600 dark:bg-green-500 hover:bg-green-700 dark:hover:bg-green-600 text-white font-bold py-3 px-8 rounded-lg shadow-md transition-all duration-300 transform hover:scale-105">
                View Freelancer List
              </button>
            </Link>
          </section>
        </main>

        <footer className="absolute bottom-4 left-0 right-0 py-4 text-center text-gray-500 dark:text-gray-400 text-sm">
          <p>&copy; 2025 CDN. All rights reserved.</p>
        </footer>
      </div>
    </>
  );
};

export default LandingPage;